using System.Collections.Immutable;

namespace BrilliantWorld.Core;

public readonly record struct CommodityAmount(CommodityId Commodity, long Quantity);

/// <summary>One atomic stock transformation. Empty outputs record an explicit demand or loss sink.</summary>
public readonly record struct CommodityProduction(long Sequence, long Tick, StockAccount Account,
    string Recipe, ImmutableArray<CommodityAmount> Inputs, ImmutableArray<CommodityAmount> Outputs);

public sealed partial class CommodityStocks
{
    private readonly List<CommodityProduction> _productions = [];

    public IReadOnlyList<CommodityProduction> Productions => _productions.AsReadOnly();

    public bool TryProduce(StockAccount account, string recipe, IReadOnlyList<CommodityAmount> inputs,
        IReadOnlyList<CommodityAmount> outputs, out CommodityProduction? production)
    {
        production = null;
        return !IsTransitAccount(account) && ApplyProduction(account, recipe, inputs, outputs, _world.Tick,
            out production);
    }

    private bool ApplyProduction(StockAccount account, string recipe, IReadOnlyList<CommodityAmount> inputs,
        IReadOnlyList<CommodityAmount> outputs, long tick, out CommodityProduction? production)
    {
        production = null;
        if (!_accounts.Contains(account) || !IsValid(new CommodityId(recipe)) || inputs is null || outputs is null
            || inputs.Count == 0 || !TryNormalize(inputs, out var consumed) || !TryNormalize(outputs, out var produced))
            return false;

        var finalBalances = new Dictionary<CommodityId, long>();
        foreach (CommodityAmount input in consumed)
        {
            long available = _balances.GetValueOrDefault((account, input.Commodity));
            if (available < input.Quantity)
                return false;

            finalBalances.Add(input.Commodity, available - input.Quantity);
        }

        foreach (CommodityAmount output in produced)
        {
            if (!finalBalances.TryGetValue(output.Commodity, out long remaining))
                remaining = _balances.GetValueOrDefault((account, output.Commodity));

            if (remaining > long.MaxValue - output.Quantity)
                return false;

            finalBalances[output.Commodity] = remaining + output.Quantity;
        }

        production = new CommodityProduction(NextSequence, tick, account, recipe, consumed, produced);
        foreach (var (commodity, quantity) in finalBalances)
        {
            if (quantity == 0)
                _balances.Remove((account, commodity));
            else
                _balances[(account, commodity)] = quantity;
        }
        _productions.Add(production.Value);
        return true;
    }

    private void RestoreProduction(CommodityProduction recorded)
    {
        if (recorded.Inputs.IsDefault || recorded.Outputs.IsDefault
            || (IsTransitAccount(recorded.Account) && (recorded.Recipe != "base:shipment-loss"
                || recorded.Inputs.Length != 1 || recorded.Outputs.Length != 0
                || !IsValid(recorded.Inputs[0].Commodity)
                || Quantity(recorded.Account, recorded.Inputs[0].Commodity) != recorded.Inputs[0].Quantity))
            || !ApplyProduction(recorded.Account, recorded.Recipe, recorded.Inputs, recorded.Outputs, recorded.Tick,
                out var applied)
            || applied is not { } restored || restored.Sequence != recorded.Sequence
            || !restored.Inputs.SequenceEqual(recorded.Inputs) || !restored.Outputs.SequenceEqual(recorded.Outputs))
            throw new InvalidDataException($"Invalid production at sequence {recorded.Sequence}.");
    }

    private static bool TryNormalize(IReadOnlyList<CommodityAmount> amounts, out ImmutableArray<CommodityAmount> normalized)
    {
        normalized = [];
        var seen = new HashSet<CommodityId>();
        foreach (CommodityAmount amount in amounts)
        {
            if (!IsValid(amount.Commodity) || amount.Quantity <= 0 || !seen.Add(amount.Commodity))
                return false;
        }

        normalized = [.. amounts.OrderBy(amount => amount.Commodity.Value, StringComparer.Ordinal)];
        return true;
    }
}
