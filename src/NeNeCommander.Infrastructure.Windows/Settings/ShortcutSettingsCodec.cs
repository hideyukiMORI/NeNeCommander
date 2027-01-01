using System.Collections.Generic;
using System.Text.Json;
using NeNeCommander.Application.Settings;
using NeNeCommander.Application.Windowing;

namespace NeNeCommander.Infrastructure.Windows.Settings;

internal static class ShortcutSettingsCodec
{
    internal static void Write(Utf8JsonWriter writer, ShortcutCatalog catalog)
    {
        writer.WriteString("foregroundKey", catalog.Toggle?.Label);
        writer.WriteStartArray("applications");
        foreach (RegisteredApp item in catalog.Apps)
        {
            writer.WriteStartObject();
            writer.WriteString("path", item.Path.CanonicalText);
            writer.WriteString("key", item.Shortcut.Label);
            writer.WriteBoolean("reuse", item.Options.Reuse);
            writer.WriteBoolean("placeNew", item.Options.PlaceNew);
            writer.WriteBoolean("placeExisting", item.Options.PlaceExisting);
            if (item.Placement is AppPlacement position)
            {
                writer.WriteStartObject("placement");
                writer.WriteString("monitor", position.Monitor);
                writer.WriteNumber("left", position.Bounds.Left);
                writer.WriteNumber("top", position.Bounds.Top);
                writer.WriteNumber("width", position.Bounds.Width);
                writer.WriteNumber("height", position.Bounds.Height);
                writer.WriteEndObject();
            }
            else
            {
                writer.WriteNull("placement");
            }
            writer.WriteEndObject();
        }
        writer.WriteEndArray();
    }

    internal static ShortcutCatalog? Read(JsonElement root)
    {
        if (!root.TryGetProperty("applications", out JsonElement entries))
        {
            return ShortcutCatalog.Empty;
        }
        if (entries.ValueKind != JsonValueKind.Array || entries.GetArrayLength() > 36)
        {
            return null;
        }
        List<RegisteredApp> apps = [];
        foreach (JsonElement item in entries.EnumerateArray())
        {
            if (ReadApp(item) is not RegisteredApp app)
            {
                return null;
            }
            apps.Add(app);
        }
        return ShortcutCatalog.Create(root.GetProperty("foregroundKey").GetString(), apps);
    }

    private static RegisteredApp? ReadApp(JsonElement item)
    {
        if (item.ValueKind != JsonValueKind.Object || SettingsDocumentValidator.ValidateExactProperties(
            item, ["path", "key", "reuse", "placeNew", "placeExisting", "placement"]) is not null)
        {
            return null;
        }
        JsonElement geometry = item.GetProperty("placement");
        AppPlacement? placement = ReadPlacement(geometry);
        LaunchOptions options = new()
        {
            Reuse = item.GetProperty("reuse").GetBoolean(),
            PlaceNew = item.GetProperty("placeNew").GetBoolean(),
            PlaceExisting = item.GetProperty("placeExisting").GetBoolean(),
        };
        return placement is null && geometry.ValueKind != JsonValueKind.Null ? null :
            RegisteredApp.Create(item.GetProperty("path").GetString(), item.GetProperty("key").GetString(), options, placement);
    }

    private static AppPlacement? ReadPlacement(JsonElement item)
    {
        return item.ValueKind == JsonValueKind.Object && SettingsDocumentValidator.ValidateExactProperties(
            item, ["monitor", "left", "top", "width", "height"]) is null &&
            item.GetProperty("left").TryGetInt32(out int x) && item.GetProperty("top").TryGetInt32(out int y) &&
            item.GetProperty("width").TryGetInt32(out int w) && w > 0 &&
            item.GetProperty("height").TryGetInt32(out int h) && h > 0
                ? AppPlacement.Create(item.GetProperty("monitor").GetString(), WindowBounds.Create(x, y, w, h))
                : null;
    }
}
