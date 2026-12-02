using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BrilliantWorld.Core;

public sealed record MaterialDefinition(
    [property: JsonRequired] string Id,
    [property: JsonRequired] ImmutableArray<string> Tags,
    [property: JsonRequired] int DensityGramsPerLiter,
    [property: JsonRequired] int Hardness);

public sealed record ItemDefinition(
    [property: JsonRequired] string Id,
    [property: JsonRequired] ImmutableArray<string> Tags,
    [property: JsonRequired] ImmutableArray<string> MaterialIds,
    [property: JsonRequired] int DefaultMassGrams,
    [property: JsonRequired] string PresentationKey);

public sealed record RecipeSlot(
    [property: JsonRequired] string Name,
    [property: JsonRequired] int Quantity,
    [property: JsonRequired] ImmutableArray<string> ItemTags,
    [property: JsonRequired] ImmutableArray<string> MaterialTags,
    string? ItemId = null,
    int? MinimumHardness = null);

public sealed record RecipeDefinition(
    [property: JsonRequired] string Id,
    [property: JsonRequired] ImmutableArray<RecipeSlot> Slots,
    [property: JsonRequired] string OutputItemId,
    [property: JsonRequired] int OutputQuantity,
    [property: JsonRequired] int DurationTicks,
    string? ToolItemId = null,
    string? WorkstationItemId = null);

/// <summary>Engine-independent authored definitions, validated before they can enter a simulation.</summary>
public sealed class ContentCatalog
{
    public const int SchemaVersion = 1;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        AllowDuplicateProperties = false
    };

    private ContentCatalog(CatalogDocument document)
    {
        Require(document.Version == SchemaVersion, $"Unsupported content catalog version {document.Version}.");

        Materials = Index(document.Materials, definition => definition.Id, "material");
        Items = Index(document.Items, definition => definition.Id, "item");
        Recipes = Index(document.Recipes, definition => definition.Id, "recipe");

        foreach (MaterialDefinition material in Materials.Values)
        {
            ValidateTags(material.Tags, material.Id);
            Require(material.DensityGramsPerLiter > 0, $"Material '{material.Id}' requires a positive density.");
            Require(material.Hardness is >= 0 and <= 100, $"Material '{material.Id}' hardness must be between 0 and 100.");
        }

        foreach (ItemDefinition item in Items.Values)
        {
            ValidateTags(item.Tags, item.Id);
            ValidateUnique(item.MaterialIds, $"Item '{item.Id}' material IDs");
            foreach (string materialId in item.MaterialIds)
                Require(Materials.ContainsKey(materialId), $"Item '{item.Id}' refers to unknown material '{materialId}'.");
            Require(item.DefaultMassGrams > 0, $"Item '{item.Id}' requires a positive default mass.");
            Require(IsToken(item.PresentationKey), $"Item '{item.Id}' has an invalid presentation key.");
        }

        foreach (RecipeDefinition recipe in Recipes.Values)
            ValidateRecipe(recipe);
    }

    public IReadOnlyDictionary<string, MaterialDefinition> Materials { get; }
    public IReadOnlyDictionary<string, ItemDefinition> Items { get; }
    public IReadOnlyDictionary<string, RecipeDefinition> Recipes { get; }

    public static ContentCatalog LoadJson(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        try
        {
            CatalogDocument document = JsonSerializer.Deserialize<CatalogDocument>(json, JsonOptions)
                ?? throw new InvalidDataException("The content catalog is empty.");
            return new(document);
        }
        catch (JsonException error)
        {
            throw new InvalidDataException($"Invalid content catalog JSON at {error.Path ?? "$"}.", error);
        }
    }

    /// <summary>Checks the authored constraints for one proposed component and its material.</summary>
    public bool AcceptsIngredient(string recipeId, string slotName, string itemId, string? materialId)
    {
        if (!Recipes.TryGetValue(recipeId, out RecipeDefinition? recipe) ||
            !Items.TryGetValue(itemId, out ItemDefinition? item))
            return false;

        RecipeSlot? slot = recipe.Slots.FirstOrDefault(candidate => candidate.Name == slotName);
        return slot is not null && AcceptsIngredient(slot, item, materialId);
    }

    private void ValidateRecipe(RecipeDefinition recipe)
    {
        Require(Items.ContainsKey(recipe.OutputItemId ?? ""), $"Recipe '{recipe.Id}' has an unknown output item.");
        Require(recipe.OutputQuantity > 0, $"Recipe '{recipe.Id}' requires a positive output quantity.");
        Require(recipe.DurationTicks > 0, $"Recipe '{recipe.Id}' requires a positive duration.");
        Require(recipe.ToolItemId is null || Items.ContainsKey(recipe.ToolItemId),
            $"Recipe '{recipe.Id}' refers to unknown tool '{recipe.ToolItemId}'.");
        Require(recipe.WorkstationItemId is null || Items.ContainsKey(recipe.WorkstationItemId),
            $"Recipe '{recipe.Id}' refers to unknown workstation '{recipe.WorkstationItemId}'.");
        Require(!recipe.Slots.IsDefaultOrEmpty, $"Recipe '{recipe.Id}' requires input slots.");

        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (RecipeSlot slot in recipe.Slots)
        {
            Require(slot is not null && IsToken(slot.Name) && names.Add(slot.Name),
                $"Recipe '{recipe.Id}' has an invalid or duplicate slot name.");
            string label = $"Recipe '{recipe.Id}' slot '{slot!.Name}'";
            Require(slot.Quantity > 0, $"{label} requires a positive input quantity.");
            Require(slot.ItemId is null || Items.ContainsKey(slot.ItemId),
                $"{label} refers to unknown item '{slot.ItemId}'.");
            Require(slot.MinimumHardness is null or >= 0 and <= 100,
                $"{label} minimum hardness must be between 0 and 100.");
            ValidateTags(slot.ItemTags, label);
            ValidateTags(slot.MaterialTags, label);
            Require(Items.Values.Any(item => item.MaterialIds.IsEmpty
                    ? AcceptsIngredient(slot, item, null)
                    : item.MaterialIds.Any(material => AcceptsIngredient(slot, item, material))),
                $"{label} cannot bind to any item and material in the catalog.");
        }
    }

    private bool AcceptsIngredient(RecipeSlot slot, ItemDefinition item, string? materialId)
    {
        if ((slot.ItemId is not null && item.Id != slot.ItemId) || !slot.ItemTags.All(item.Tags.Contains))
            return false;

        if (materialId is null)
            return item.MaterialIds.IsEmpty && slot.MaterialTags.IsEmpty && slot.MinimumHardness is null;

        return item.MaterialIds.Contains(materialId) && Materials.TryGetValue(materialId, out MaterialDefinition? material)
            && slot.MaterialTags.All(material.Tags.Contains)
            && (slot.MinimumHardness is null || material.Hardness >= slot.MinimumHardness);
    }

    private static ImmutableSortedDictionary<string, T> Index<T>(
        ImmutableArray<T> definitions, Func<T, string> getId, string kind) where T : class
    {
        Require(!definitions.IsDefault, $"Missing {kind} definitions.");
        var index = ImmutableSortedDictionary.CreateBuilder<string, T>(StringComparer.Ordinal);
        foreach (T definition in definitions)
        {
            Require(definition is not null, $"The catalog has a null {kind} definition.");
            string id = getId(definition!);
            Require(IsNamespaced(id), $"Invalid {kind} ID '{id}'. Expected namespace:name.");
            Require(index.TryAdd(id, definition!), $"Duplicate {kind} ID '{id}'.");
        }
        return index.ToImmutable();
    }

    private static void ValidateTags(ImmutableArray<string> tags, string owner)
    {
        ValidateUnique(tags, $"{owner} tags");
        Require(tags.All(IsToken), $"{owner} has an invalid tag.");
    }

    private static void ValidateUnique(ImmutableArray<string> values, string label)
    {
        Require(!values.IsDefault, $"{label} are missing.");
        var unique = new HashSet<string>(StringComparer.Ordinal);
        Require(values.All(value => !string.IsNullOrEmpty(value) && unique.Add(value)),
            $"{label} contain a missing or duplicate value.");
    }

    private static bool IsNamespaced(string? value)
    {
        if (value is null)
            return false;
        int separator = value.IndexOf(':');
        return separator > 0 && IsToken(value[..separator]) && IsToken(value[(separator + 1)..]);
    }

    private static bool IsToken(string? value) =>
        !string.IsNullOrEmpty(value) && value[0] is >= 'a' and <= 'z'
        && value.All(character => character is >= 'a' and <= 'z' or >= '0' and <= '9' or '.' or '_' or '-');

    private static void Require(bool valid, string message)
    {
        if (!valid)
            throw new InvalidDataException(message);
    }

    private sealed record CatalogDocument(
        [property: JsonRequired] int Version,
        [property: JsonRequired] ImmutableArray<MaterialDefinition> Materials,
        [property: JsonRequired] ImmutableArray<ItemDefinition> Items,
        [property: JsonRequired] ImmutableArray<RecipeDefinition> Recipes);
}
