using System.Text.Json.Nodes;
using BrilliantWorld.Core;

internal static class CatalogSpecs
{
    internal static void Run()
    {
        ContentCatalog catalog = ContentCatalog.LoadJson(BladeCatalog);
        Check(catalog.Materials.Keys.SequenceEqual(new[] { "bw:bronze", "bw:iron", "bw:oak" }),
            "Material iteration did not use stable ID order.");
        RecipeDefinition recipe = catalog.Recipes["bw:assemble-blade"];
        Check(recipe.OutputItemId == "bw:knife" && recipe.OutputQuantity == 1
            && recipe.DurationTicks == 3 && recipe.ToolItemId == "bw:hammer", "Recipe execution inputs were not retained.");
        foreach (string material in new[] { "bw:bronze", "bw:iron" })
            Check(catalog.AcceptsIngredient(recipe.Id, "blade", "bw:blade", material), "Compatible metal was rejected.");
        Check(catalog.AcceptsIngredient(recipe.Id, "grip", "bw:grip", "bw:oak"), "Oak grip was rejected.");
        Check(!catalog.AcceptsIngredient(recipe.Id, "blade", "bw:blade", "bw:oak")
            && !catalog.AcceptsIngredient(recipe.Id, "blade", "bw:grip", "bw:oak")
            && !catalog.AcceptsIngredient(recipe.Id, "grip", "bw:grip", null)
            && !catalog.AcceptsIngredient(recipe.Id, "unknown", "bw:blade", "bw:iron"), "An invalid slot binding was accepted.");

        var shuffled = Parse();
        var materials = shuffled["materials"]!.AsArray();
        shuffled["materials"] = new JsonArray(materials.Reverse().Select(material => material!.DeepClone()).ToArray());
        var items = shuffled["items"]!.AsArray();
        shuffled["items"] = new JsonArray(items.Reverse().Select(item => item!.DeepClone()).ToArray());
        ContentCatalog reloaded = ContentCatalog.LoadJson(shuffled.ToJsonString());
        Check(reloaded.Materials.Keys.SequenceEqual(catalog.Materials.Keys)
            && reloaded.Items.Keys.SequenceEqual(catalog.Items.Keys)
            && reloaded.AcceptsIngredient(recipe.Id, "blade", "bw:blade", "bw:iron"),
            "Document order changed catalog iteration or compatibility.");

        Reject(catalog => catalog["version"] = 4, "Unsupported");
        Reject(catalog => catalog["items"]!.AsArray().Add(catalog["items"]![0]!.DeepClone()), "Duplicate item");
        Reject(catalog => catalog["items"]![0]!["materialIds"]![0] = "bw:missing", "unknown material");
        Reject(catalog => catalog["recipes"]![0]!["outputItemId"] = "bw:missing", "unknown output");
        Reject(catalog => catalog["recipes"]![0]!["toolItemId"] = "bw:missing", "unknown tool");
        Reject(catalog => catalog["recipes"]![0]!["workstationItemId"] = "bw:missing", "unknown workstation");
        Reject(catalog => catalog["recipes"]![0]!["slots"]![0]!["quantity"] = 0, "positive input");
        Reject(catalog => catalog["recipes"]![0]!["outputQuantity"] = -1, "positive output");
        Reject(catalog => catalog["materials"]![0]!["hardness"] = 101, "hardness");
        Reject(catalog => catalog["materials"]![0]!["densityGramsPerLiter"] = 0, "positive density");
        Reject(catalog => catalog["recipes"]![0]!["slots"]![1]!["name"] = "blade", "duplicate slot");
        Reject(catalog => catalog["recipes"]![0]!["slots"]![0]!["itemId"] = "bw:grip", "cannot bind");
        Reject(catalog => catalog["recipes"]![0]!["slots"]![0]!["minimumHardness"] = 99, "cannot bind");
        Reject(catalog => catalog["materials"]![0]!["id"] = "bad key", "Invalid material ID");
        Reject(catalog => catalog["materials"]![0]!["densityGramsPerLiter"] = "Infinity", "Invalid content catalog JSON");
    }

    private static JsonObject Parse() => JsonNode.Parse(BladeCatalog)!.AsObject();

    private static void Reject(Action<JsonObject> change, string expectedMessage)
    {
        JsonObject input = Parse();
        change(input);
        try
        {
            ContentCatalog.LoadJson(input.ToJsonString());
        }
        catch (InvalidDataException error) when (error.Message.Contains(expectedMessage, StringComparison.Ordinal))
        {
            return;
        }
        throw new InvalidOperationException($"Expected invalid catalog result containing '{expectedMessage}'.");
    }

    private static void Check(bool valid, string message)
    {
        if (!valid)
            throw new InvalidOperationException(message);
    }

    private const string BladeCatalog = """
        {
          "version": 1,
          "materials": [
            { "id": "bw:oak", "tags": ["wood"], "densityGramsPerLiter": 740, "hardness": 24 },
            { "id": "bw:iron", "tags": ["metal"], "densityGramsPerLiter": 7874, "hardness": 65 },
            { "id": "bw:bronze", "tags": ["metal"], "densityGramsPerLiter": 8800, "hardness": 52 }
          ],
          "items": [
            { "id": "bw:blade", "tags": ["component.blade"], "materialIds": ["bw:iron", "bw:bronze"], "defaultMassGrams": 125, "presentationKey": "blade" },
            { "id": "bw:grip", "tags": ["component.grip"], "materialIds": ["bw:oak"], "defaultMassGrams": 80, "presentationKey": "grip" },
            { "id": "bw:knife", "tags": ["weapon"], "materialIds": ["bw:bronze", "bw:iron"], "defaultMassGrams": 205, "presentationKey": "knife" },
            { "id": "bw:hammer", "tags": ["tool"], "materialIds": [], "defaultMassGrams": 850, "presentationKey": "hammer" },
            { "id": "bw:bench", "tags": ["workstation"], "materialIds": [], "defaultMassGrams": 10000, "presentationKey": "bench" }
          ],
          "recipes": [
            {
              "id": "bw:assemble-blade",
              "slots": [
                { "name": "blade", "quantity": 1, "itemTags": ["component.blade"], "materialTags": ["metal"], "minimumHardness": 50 },
                { "name": "grip", "quantity": 1, "itemId": "bw:grip", "itemTags": ["component.grip"], "materialTags": ["wood"] }
              ],
              "outputItemId": "bw:knife",
              "outputQuantity": 1,
              "durationTicks": 3,
              "toolItemId": "bw:hammer",
              "workstationItemId": "bw:bench"
            }
          ]
        }
        """;
}
