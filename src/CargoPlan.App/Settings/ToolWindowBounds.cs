using System.Text.Json.Serialization;

namespace CargoPlan.App.Settings;

/// <summary>
/// Where the tool windows stood last (K14), written by their <see cref="WindowBoundsSaver"/>. null = never moved: the
/// settings window opens next to the overlay, the editor centred on it. Only what was saved is written.
/// </summary>
public sealed record ToolWindowBounds(
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] WindowBounds? Settings = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] WindowBounds? Editor = null);
