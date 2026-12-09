// WPF projects leave System.IO out of the implicit usings (Path clashes with System.Windows.Shapes.Path).
using System.Globalization;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using CargoPlan.App.Updates;
using CargoPlan.Core.Json;
using CargoPlan.Core.Routing;

namespace CargoPlan.App.Settings;

/// <summary>Reads and writes settings.json. The file boundary: only here are file and JSON errors expected (D13).</summary>
public static class SettingsStore
{
    public const int SupportedSchemaVersion = 3;

    /// <summary>
    /// Schema 1 (T3.4–T3.15) is schema 2 without <c>appearance</c>; schema 2 (to v0.3.x) is 3 with the ContractTracker keys
    /// and the framing from before the perspective view (T10.4a, D105). Both go through <see cref="Migrate"/> first, so the
    /// strict options see a schema 3 file. Not written back on loading: the file stays as the player left it until a change
    /// (D31), unless the migration took a key the player set (the session's <c>WriteBack</c>).
    /// </summary>
    private const int OldestReadableSchemaVersion = 1;

    // The orthographic view's framing per ship before D83: an entry with any of them meant nothing for the perspective
    // view, the code before the migration dropped it whole.
    private static readonly string[] OrthographicCameraKeys = ["pxPerCell", "panX", "panY"];

    /// <summary>
    /// %LocalAppData%\SC-CargoPlan\settings.json. Not next to the EXE (Program Files needs admin rights),
    /// not in the roaming %AppData%: window bounds belong to this machine's monitor layout.
    /// </summary>
    public static string DefaultPath => Path.Combine(AppFolders.LocalRoot, "settings.json");

    /// <summary>
    /// Missing file = defaults, no problem. Broken file or unknown schema version = defaults plus a problem
    /// text for the overlay; the file is left as it is, so a reader bug can't destroy it. Appearance values out of
    /// range or not a colour, an unknown legend position and an unknown tool window theme, are corrected one by one (<see cref="AppearanceRules"/>), the problem lists them, the rest
    /// applies. The result always has the current schema version; an older file is migrated first (<see cref="Migrate"/>).
    /// </summary>
    public static SettingsLoad Load(string path)
    {
        if (!File.Exists(path))
        {
            return new(AppSettings.Default, null);
        }

        try
        {
            // A tree first, so the migration can take keys out before the strict options see them (T10.4a, F1).
            // Source: https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonnode.parse (Stream overload)
            // Source: https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializer.deserialize (JsonNode, JsonTypeInfo<TValue>)
            JsonNode? root;
            using (var stream = File.OpenRead(path))
            {
                root = JsonNode.Parse(stream);
            }

            var (settings, removed, unknown) = MigratedSettings(root);

            // After deserializing instead of Core's SchemaVersion.Check (internal there): one comparison,
            // and Core stays unchanged.
            if (settings.SchemaVersion is < OldestReadableSchemaVersion or > SupportedSchemaVersion)
            {
                return new(AppSettings.Default, Problem(path, $"schemaVersion {settings.SchemaVersion} is not supported."));
            }

            var (appearance, appearanceProblems) = AppearanceRules.Normalize(settings.Appearance);
            var (legend, legendProblems) = AppearanceRules.Normalize(settings.Legend);
            var (theme, themeProblems) = AppearanceRules.NormalizeToolWindowTheme(settings.ToolWindowTheme);
            var (shipOutline, shipOutlineProblems) = AppearanceRules.NormalizeShipOutline(settings.ShipOutline);
            var (holoOpacity, holoOpacityProblems) = AppearanceRules.NormalizeHoloOpacity(settings.HoloOpacity);
            var (holoHull, holoHullProblems) = AppearanceRules.NormalizeHoloColor("holoHullColor", settings.HoloHullColor, AppearanceRules.DefaultHoloHullColor);
            var (holoEdge, holoEdgeProblems) = AppearanceRules.NormalizeHoloColor("holoEdgeColor", settings.HoloEdgeColor, AppearanceRules.DefaultHoloEdgeColor);
            var (shipView, shipViewProblems) = AppearanceRules.Normalize(settings.ShipView);
            var (updates, updatesProblems) = Normalize(settings.Updates);
            var (shipData, shipDataProblems) = NormalizeShipData(settings.ShipData);
            var (routes, routesProblems) = NormalizeRoutes(settings.Routes);
            var (vr, vrProblems) = NormalizeVr(settings.Vr);
            if (unknown is not null)
            {
                AppLog.Write("Settings", $"{path}: kept unknown section(s) {string.Join(", ", unknown.Keys.Select(k => $"\"{k}\""))} as they are");
            }

            return new(
                settings with
                {
                    SchemaVersion = SupportedSchemaVersion,
                    Appearance = appearance,
                    Legend = legend,
                    ToolWindowTheme = theme,
                    ShipOutline = shipOutline,
                    HoloOpacity = holoOpacity,
                    HoloHullColor = holoHull,
                    HoloEdgeColor = holoEdge,
                    ShipView = shipView,
                    Updates = updates,
                    ShipData = shipData,
                    Routes = routes,
                    Vr = vr,
                    UnknownSections = unknown,
                },
                Corrections([
                    .. legendProblems, .. appearanceProblems, .. themeProblems, .. shipOutlineProblems, .. holoOpacityProblems,
                    .. holoHullProblems, .. holoEdgeProblems, .. shipViewProblems, .. updatesProblems, .. shipDataProblems,
                    .. routesProblems, .. vrProblems, .. MisspeltSectionLines(unknown)]),
                removed);
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            var problem = Problem(path, ex.Message);
            AppLog.Write("Settings", $"{problem} [{ex.GetType().Name}]");
            return new(AppSettings.Default, problem);
        }
    }

    /// <summary>
    /// The tree migrated and read with the strict options. A key twice in one object (edited by hand) makes the tree throw
    /// an ArgumentException when it builds that object; it costs the file like a typo (T10.4a, D105), never the start.
    /// Before the migration the serializer let the last one win.
    /// </summary>
    /// <exception cref="JsonException">The file isn't valid settings.</exception>
    private static (AppSettings Settings, string? Removed, IReadOnlyDictionary<string, JsonElement>? Unknown) MigratedSettings(JsonNode? root)
    {
        try
        {
            var removed = root is JsonObject file ? Migrate(file) : null;
            var unknown = root is JsonObject migrated ? TakeUnknownSections(migrated) : null;
            var settings = root.Deserialize(SettingsJsonContext.Default.AppSettings) ?? throw new JsonException("The file contains null.");
            return (settings, removed, unknown);
        }
        catch (ArgumentException ex)
        {
            throw new JsonException($"A key appears twice: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// The top-level keys this version reads, from the generated contract (not a list by hand), in its order. A
    /// <c>[JsonIgnore]</c> property (<c>effectiveVr</c>, <c>unknownSections</c>) is in the contract too, without getter and
    /// setter (seen with STJ 10, guarded by a test), so it doesn't count.
    /// Source: https://learn.microsoft.com/dotnet/api/system.text.json.serialization.metadata.jsontypeinfo.properties
    /// </summary>
    private static readonly string[] KnownKeys =
        [.. SettingsJsonContext.Default.AppSettings.Properties.Where(p => p.Get is not null || p.Set is not null).Select(p => p.Name)];

    /// <summary>
    /// Takes every unknown <b>object</b> at the top level out of the tree, so the strict options never see it (T14.3a, D105
    /// addendum T14.0). An unknown scalar, array or null stays and costs the file as before: the flat keys (<c>ship</c>,
    /// <c>shipOutline</c>, …) are scalars, and a typo there must still show. Names compare as the reader does, by case.
    /// </summary>
    /// <returns>The sections by name, in the file's order; null if there were none.</returns>
    private static Dictionary<string, JsonElement>? TakeUnknownSections(JsonObject file)
    {
        var names = file.Where(p => p.Value is JsonObject && !KnownKeys.Contains(p.Key, StringComparer.Ordinal)).Select(p => p.Key).ToList();
        if (names.Count == 0)
        {
            return null;
        }

        Dictionary<string, JsonElement> sections = new(StringComparer.Ordinal);
        foreach (var name in names)
        {
            // A JsonElement can't change; Clone outlives the document. Source: https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement.clone
            using var document = JsonDocument.Parse(file[name]!.ToJsonString());
            sections[name] = document.RootElement.Clone();
            file.Remove(name);
        }

        return sections;
    }

    /// <summary>
    /// One line per kept section whose name is close to a known key (K1 of the T14.3a approval): the same ignoring case,
    /// or at most <see cref="MisspeltDistance"/> edits away. A name like none ("future") gets no line, only the log's.
    /// </summary>
    private static IEnumerable<string> MisspeltSectionLines(IReadOnlyDictionary<string, JsonElement>? unknown)
    {
        foreach (var name in unknown?.Keys ?? [])
        {
            var lower = name.ToLowerInvariant();
            var closest = KnownKeys
                .Select(known => (Known: known, Distance: EditDistance(lower, known.ToLowerInvariant())))
                .Where(k => k.Distance <= MisspeltDistance)
                .OrderBy(k => k.Distance)
                .FirstOrDefault();
            if (closest.Known is { } known)
            {
                yield return $"section \"{name}\" is unknown and kept as it is – did you mean \"{known}\"? Those settings use their defaults.";
            }
        }
    }

    private const int MisspeltDistance = 2;

    /// <summary>Levenshtein distance: insertions, deletions and substitutions, one row at a time.</summary>
    private static int EditDistance(string a, string b)
    {
        var row = Enumerable.Range(0, b.Length + 1).ToArray();
        for (var i = 1; i <= a.Length; i++)
        {
            var diagonal = row[0];
            row[0] = i;
            for (var j = 1; j <= b.Length; j++)
            {
                var above = row[j];
                row[j] = Math.Min(Math.Min(row[j] + 1, row[j - 1] + 1), diagonal + (a[i - 1] == b[j - 1] ? 0 : 1));
                diagonal = above;
            }
        }

        return row[b.Length];
    }

    /// <summary>
    /// Schema 1 or 2 → 3 in place (T10.4a, D105): <c>contractTracker</c> and <c>hotkeys.syncContractTracker</c> go,
    /// a camera framed before the perspective view goes whole (any of <c>pxPerCell</c>, <c>panX</c>, <c>panY</c> set), the
    /// three keys go from every other camera, <c>schemaVersion</c> becomes 3. Nothing else changes: a typo still meets the
    /// strict options and costs the file, as before. Any other version is left as it is for the check after reading.
    /// </summary>
    /// <returns>The notice for a sync hotkey the player had set; null if there was none.</returns>
    internal static string? Migrate(JsonObject file)
    {
        if (file["schemaVersion"] is not JsonValue version || !version.TryGetValue(out int schema)
            || schema is < OldestReadableSchemaVersion or >= SupportedSchemaVersion)
        {
            return null;
        }

        string? removed = null;
        file.Remove("contractTracker");
        if (file["hotkeys"] is JsonObject hotkeys)
        {
            if (hotkeys["syncContractTracker"] is JsonValue sync && sync.TryGetValue(out string? key) && !string.IsNullOrWhiteSpace(key))
            {
                removed = SyncHotkeyRemovedText(key);
            }

            hotkeys.Remove("syncContractTracker");
        }

        if (file["shipView"] is JsonObject { } shipView && shipView["cameras"] is JsonObject cameras)
        {
            foreach (var (ship, camera) in cameras.ToList())
            {
                if (camera is not JsonObject entry)
                {
                    continue;
                }

                // A JSON null reads as a null node: only a set value counts.
                if (OrthographicCameraKeys.Any(k => entry[k] is not null))
                {
                    cameras.Remove(ship);
                }
                else
                {
                    Array.ForEach(OrthographicCameraKeys, k => entry.Remove(k));
                }
            }
        }

        file["schemaVersion"] = SupportedSchemaVersion;
        return removed;
    }

    /// <summary>
    /// Checks the update section (D109): a skipped version that is no version skips nothing, with a line; the rest applies.
    /// </summary>
    private static (UpdateSettings Updates, IReadOnlyList<string> Problems) Normalize(UpdateSettings updates) =>
        updates.SkippedVersion is { } skipped && !ReleaseVersion.TryParse(skipped, out _)
            ? (updates with { SkippedVersion = null }, [$"updates.skippedVersion \"{skipped}\" is not a version (like 0.5.0), skipping none."])
            : (updates, []);

    /// <summary>The ship data section (T12.3) the same way: a skipped release that is no data release tag skips none.</summary>
    private static (UpdateSettings ShipData, IReadOnlyList<string> Problems) NormalizeShipData(UpdateSettings shipData) =>
        shipData.SkippedVersion is { } skipped && !Core.ShipData.ShipDataVersion.TryParse(skipped, out _)
            ? (shipData with { SkippedVersion = null }, [$"shipData.skippedVersion \"{skipped}\" is not a data release (like ships-2026.11.1), skipping none."])
            : (shipData, []);

    /// <summary>The route planner's section (T13.2): a word out of the format falls back to its default, with a line.</summary>
    private static (RoutesSettings Routes, IReadOnlyList<string> Problems) NormalizeRoutes(RoutesSettings routes)
    {
        List<string> problems = [];
        if (routes.Tab is not (RoutesSettings.CargoTab or RoutesSettings.PlanTab))
        {
            problems.Add($"routes.tab \"{routes.Tab}\" is not cargo or plan, using cargo.");
            routes = routes with { Tab = RoutesSettings.CargoTab };
        }

        // K13: true is what a missing key says; kept as null, so the next save leaves the key out for v0.8.0.
        if (routes.ShowPlanTab == true)
        {
            routes = routes with { ShowPlanTab = null };
        }

        if (!EnumWords.TryParse<HaulRank>(routes.Rank, out _))
        {
            problems.Add($"routes.rank \"{routes.Rank}\" is not a rank (trainee … master), using master.");
            routes = routes with { Rank = RoutesSettings.AnyRank };
        }

        if (routes.Faction is { } faction && !EnumWords.TryParse<HaulFaction>(faction, out _))
        {
            problems.Add($"routes.faction \"{faction}\" is not hh or cfp, using none.");
            routes = routes with { Faction = null };
        }

        // "hub": null in the file is the default, as a missing key is.
        var hubs = Core.Routing.BoardHubs.ByArea.OrderBy(h => h.Key, StringComparer.Ordinal).Select(h => h.Value).ToList();
        if (routes.Hub is null)
        {
            routes = routes with { Hub = RoutesSettings.DefaultHub };
        }
        else if (!hubs.Contains(routes.Hub, StringComparer.Ordinal))
        {
            problems.Add($"routes.hub \"{routes.Hub}\" is not a Stanton hub ({string.Join(", ", hubs)}), using {RoutesSettings.DefaultHub}.");
            routes = routes with { Hub = RoutesSettings.DefaultHub };
        }

        // The loops' times (T13.4): each out of its range falls back alone.
        var times = routes.Times;
        if (times.Station is < RoutesTimes.MinStation or > RoutesTimes.MaxStation)
        {
            problems.Add($"routes.times.station {times.Station} is not {RoutesTimes.MinStation}–{RoutesTimes.MaxStation} minutes, using {RoutesTimes.Default.Station}.");
            times = times with { Station = RoutesTimes.Default.Station };
        }

        if (times.Crate is < RoutesTimes.MinCrate or > RoutesTimes.MaxCrate)
        {
            problems.Add($"routes.times.crate {times.Crate} is not {RoutesTimes.MinCrate}–{RoutesTimes.MaxCrate} seconds, using {RoutesTimes.Default.Crate}.");
            times = times with { Crate = RoutesTimes.Default.Crate };
        }

        if (times.Jump is < RoutesTimes.MinJump or > RoutesTimes.MaxJump)
        {
            problems.Add($"routes.times.jump {times.Jump} is not {RoutesTimes.MinJump}–{RoutesTimes.MaxJump} minutes, using {RoutesTimes.Default.Jump}.");
            times = times with { Jump = RoutesTimes.Default.Jump };
        }

        // K21a (D136): the default read as written stays out of the file (WithSurface).
        if (times.SurfaceMinutes is < RoutesTimes.MinSurface or > RoutesTimes.MaxSurface)
        {
            problems.Add($"routes.times.surface {times.SurfaceMinutes} is not {RoutesTimes.MinSurface}–{RoutesTimes.MaxSurface} minutes, using {LoopTimes.DefaultSurfaceMinutes}.");
            times = times with { Surface = null };
        }

        times = times.WithSurface(times.SurfaceMinutes);
        routes = routes with { Times = times };
        if (routes.LoopsSort is not (RoutesSettings.SortByHour or RoutesSettings.SortByLoop or RoutesSettings.SortByLanding or RoutesSettings.SortByCrate))
        {
            problems.Add($"routes.loopsSort \"{routes.LoopsSort}\" is not hour, loop, landing or crate, using hour.");
            routes = routes with { LoopsSort = RoutesSettings.SortByHour };
        }

        if (routes.PlanBlock is not (RoutesSettings.BlockOpen or RoutesSettings.BlockClosed))
        {
            problems.Add($"routes.planBlock \"{routes.PlanBlock}\" is not open or closed, using open.");
            routes = routes with { PlanBlock = RoutesSettings.BlockOpen };
        }

        // K17 (P1): auto is what a missing key says, kept as null so the next save leaves the key out for v0.9.1.
        if (routes.PlanBlockStart is not (null or RoutesSettings.BlockOpen or RoutesSettings.BlockClosed))
        {
            if (routes.PlanBlockStart != RoutesSettings.BlockAuto)
            {
                problems.Add($"routes.planBlockStart \"{routes.PlanBlockStart}\" is not auto, open or closed, using auto.");
            }

            routes = routes with { PlanBlockStart = null };
        }

        // K20 (D135): all is what a missing key says, kept as null so the next save leaves the key out for v0.9.2.
        if (routes.LoopsType is not (null or RoutesSettings.TypeRing or RoutesSettings.TypeDirect or RoutesSettings.TypeSystem or RoutesSettings.TypeShuttle))
        {
            if (routes.LoopsType != RoutesSettings.TypeAll)
            {
                problems.Add($"routes.loopsType \"{routes.LoopsType}\" is not all, ring, direct, system or shuttle, using all.");
            }

            routes = routes with { LoopsType = null };
        }

        // The custom route's bar under the map (gate finding 7b): a share out of its range falls back to the default.
        if (double.IsNaN(routes.MapLegendHeight) || routes.MapLegendHeight is < RoutesSettings.MinMapLegendHeight or > RoutesSettings.MaxMapLegendHeight)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture,
                $"routes.mapLegendHeight {routes.MapLegendHeight} is not {RoutesSettings.MinMapLegendHeight}–{RoutesSettings.MaxMapLegendHeight}, using {RoutesSettings.DefaultMapLegendHeight}."));
            routes = routes with { MapLegendHeight = RoutesSettings.DefaultMapLegendHeight };
        }

        return (routes, problems);
    }

    /// <summary>
    /// The VR section (T14.3a): each value out of its range is clamped alone, with a line (D31's rule for numbers, like
    /// <c>holoOpacity</c>); null stays null, so a file without <c>vr</c> gets none written.
    /// </summary>
    private static (VrSettings? Vr, IReadOnlyList<string> Problems) NormalizeVr(VrSettings? vr)
    {
        if (vr is null)
        {
            return (null, []);
        }

        List<string> problems = [];
        double Clamp(string key, double value, double min, double max)
        {
            var clamped = Math.Clamp(value, min, max);
            if (clamped != value)
            {
                problems.Add(string.Create(CultureInfo.InvariantCulture, $"vr.{key} {value} is outside {min}–{max}, using {clamped}."));
            }

            return clamped;
        }

        var checkedVr = vr with
        {
            YawDegrees = Clamp("yawDegrees", vr.YawDegrees, -VrSettings.MaxYawDegrees, VrSettings.MaxYawDegrees),
            PitchDegrees = Clamp("pitchDegrees", vr.PitchDegrees, -VrSettings.MaxPitchDegrees, VrSettings.MaxPitchDegrees),
            DistanceMeters = Clamp("distanceMeters", vr.DistanceMeters, VrSettings.MinDistanceMeters, VrSettings.MaxDistanceMeters),
            HeightMeters = Clamp("heightMeters", vr.HeightMeters, -VrSettings.MaxHeightMeters, VrSettings.MaxHeightMeters),
            WidthMeters = Clamp("widthMeters", vr.WidthMeters, VrSettings.MinWidthMeters, VrSettings.MaxWidthMeters),
            Opacity = Clamp("opacity", vr.Opacity, VrSettings.MinOpacity, 1),
        };
        return (checkedVr, problems);
    }

    /// <summary>The notice for a sync hotkey the migration took (T10.4a): which key is free again, and how contracts come in now.</summary>
    public static string SyncHotkeyRemovedText(string hotkey) =>
        $"settings.json: hotkey {hotkey} for the ContractTracker sync was removed; contracts come in with the scan hotkey.";

    /// <summary>
    /// The notice for values <see cref="AppearanceRules"/> corrected, one line each; null if none. Shared by loading and
    /// the settings window, so a correction reads the same wherever it came from (D34).
    /// </summary>
    public static string? Corrections(IReadOnlyList<string> problems) =>
        problems.Count == 0 ? null : string.Join(Environment.NewLine, problems.Select(p => $"settings.json: {p}"));

    /// <summary>
    /// Replaces the file in one step (<see cref="AtomicFile"/>). One path for every file: the settings as a tree, the
    /// unknown sections after them as they were read (T14.3a), then written with the same encoder and indentation.
    /// Source: https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializer.serializetonode (JsonTypeInfo overload)
    /// Source: https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject.create (JsonElement overload)
    /// Source: https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonnode.writeto
    /// </summary>
    /// <exception cref="IOException">The file can't be written.</exception>
    /// <exception cref="UnauthorizedAccessException">No permission for the folder or the file.</exception>
    public static void Save(string path, AppSettings settings) =>
        AtomicFile.Write(path, stream =>
        {
            var file = JsonSerializer.SerializeToNode(settings, WriteTypeInfo)!.AsObject();
            foreach (var (name, section) in settings.UnknownSections ?? new Dictionary<string, JsonElement>())
            {
                file[name] = JsonObject.Create(section);
            }

            using var writer = new Utf8JsonWriter(stream, WriterOptions);
            file.WriteTo(writer);
        });

    /// <summary>As the serializer wrote before T14.3a: indented, '+' left alone (<see cref="WriteTypeInfo"/>).</summary>
    private static readonly JsonWriterOptions WriterOptions = new() { Indented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>settings.json.bak, next to the file.</summary>
    public static string BackupPath(string path) => path + ".bak";

    /// <summary>
    /// Copies the file as it is, byte for byte, even if it isn't JSON: a hand edit the next save would overwrite stays
    /// recoverable (T6.1). No file = nothing to keep, and an older backup stays. Once per run is the caller's job (<see cref="SettingsSession"/>).
    /// Source: https://learn.microsoft.com/dotnet/api/system.io.file.copy (overwrite overload; keeps the file's attributes)
    /// </summary>
    /// <exception cref="IOException">The backup is locked or can't be written.</exception>
    /// <exception cref="UnauthorizedAccessException">No permission, or the backup is read-only or hidden.</exception>
    public static void BackUp(string path)
    {
        if (File.Exists(path))
        {
            File.Copy(path, BackupPath(path), overwrite: true);
        }
    }

    /// <summary>
    /// The default encoder writes '+' as + (HTML-sensitive), so a hand-written "Ctrl+Alt+L" would come back as
    /// "Ctrl+Alt+L" after the next save. The relaxed encoder leaves it alone; "unsafe" only matters for JSON
    /// embedded in HTML, and this file never is. The source-generation attribute has no Encoder, hence the copy.
    /// Source: https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/character-encoding
    /// </summary>
    private static readonly JsonTypeInfo<AppSettings> WriteTypeInfo = (JsonTypeInfo<AppSettings>)
        new JsonSerializerOptions(SettingsJsonContext.Default.Options) { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }
            .GetTypeInfo(typeof(AppSettings));

    private static string Problem(string path, string reason) =>
        $"Settings not loaded, using defaults ({reason}). The next save overwrites {path}, keeping the old file as {Path.GetFileName(BackupPath(path))}.";
}

/// <summary>What <see cref="SettingsStore.Load"/> read.</summary>
/// <param name="Settings">Checked, with the current schema version; the defaults if the file couldn't be used.</param>
/// <param name="Problem">The file couldn't be used, or values were corrected (D34); null if neither.</param>
/// <param name="Removed">A key the player set that the migration took (T10.4a); null if none.</param>
public sealed record SettingsLoad(AppSettings Settings, string? Problem, string? Removed = null)
{
    /// <summary>Settings and problem alone, as every caller before T10.4a read them.</summary>
    public void Deconstruct(out AppSettings settings, out string? problem) => (settings, problem) = (Settings, Problem);
}
