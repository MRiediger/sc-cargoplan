using System.Text.Json;
using CargoPlan.Core.Json;
using CargoPlan.Core.Models;
using CargoPlan.Core.Planning;

namespace CargoPlan.Core.Plans;

/// <summary>
/// Reads and writes plan files (docs/plan-format.md): missions plus the plan with moves and ticks. Streams only;
/// where the file lives and how it is replaced safely is the caller's business (the overlay's PlanStore).
/// </summary>
public static class PlanFile
{
    /// <summary>
    /// The version the writer writes: missions with ids, crates with missions (D42), items (D68), turned or not (D71),
    /// off the ship or not (K2.2) and loaded or not (K6.4), items added by hand to a scanned mission (K6.5), the row axis
    /// (D88), the grouping and section gap (D89), contracts read by CargoPlan's own scan (D102), the sides and side overflow
    /// (D116). ContractTracker's ids, gone, detached and watermark are only read since T10.4b (D107), an older file's
    /// captures become scans.
    /// </summary>
    public const int SupportedSchemaVersion = 11;

    /// <summary>Scans, no sides (D102 to D115; v0.4.0 to v0.6.x); still read so, never written: every plan without lanes.</summary>
    public const int NoSidesSchemaVersion = 10;

    /// <summary>The row axis, grouping and section gap, ContractTracker captures and no scan (D88, D89; v0.2.0 to v0.3.1); still read, never written.</summary>
    public const int NoScanSchemaVersion = 9;

    /// <summary>
    /// ContractTracker captures, no row axis: every plan lengthwise; still read so, never written. The oldest version
    /// read: v0.1.0 wrote it, the versions before were this project's own history, never a player's (F4, T10.2b1).
    /// </summary>
    public const int NoFillRowsSchemaVersion = 8;

    private static readonly int[] ReadableSchemaVersions = [NoFillRowsSchemaVersion, NoScanSchemaVersion, NoSidesSchemaVersion, SupportedSchemaVersion];

    /// <summary>
    /// Reads a plan file for <paramref name="ship"/>, schema 8 to 11. The stream is left open. A plan for another ship
    /// loads with its own ship id and without the grid checks; the caller plans it anew (D59). So does one with a crate
    /// outside today's rack, read under <see cref="CapReason.RacksChanged"/> (K3.2).
    /// </summary>
    /// <param name="sourceName">Shown in error messages, e.g. the file path.</param>
    /// <exception cref="PlanFormatException">
    /// The content is broken, of another schema version, uses racks the ship doesn't have, or doesn't match its missions.
    /// </exception>
    public static SavedPlan Read(Stream stream, string sourceName, Ship ship) => ReadContent(stream, sourceName, ship).Plan;

    /// <summary>
    /// <see cref="Read"/>, the last scan number given in the plan (D102): the file's, at least the highest scan in the
    /// plan, 0 without either; the overlay keeps it beside the plan, outside its undo steps. And the numbers an older file's
    /// ContractTracker captures got as scans (D107), for the notice; empty without captures.
    /// </summary>
    /// <param name="sourceName">Shown in error messages, e.g. the file path.</param>
    /// <param name="sameShip">
    /// Ids that count as <paramref name="ship"/>'s: the skipped files it stands for (<c>ShipCatalog.ReplacedBy</c>, B21 K1).
    /// A plan naming one reads as a plan for <paramref name="ship"/>, grid checks included; the writer names the file's id
    /// again (<see cref="Write"/>). Null or empty: as before.
    /// </param>
    /// <exception cref="PlanFormatException">See <see cref="Read"/>.</exception>
    public static (SavedPlan Plan, int LastScanNo, IReadOnlyList<int> FromContractTracker) ReadContent(
        Stream stream, string sourceName, Ship ship, IReadOnlySet<string>? sameShip = null)
    {
        ArgumentNullException.ThrowIfNull(stream);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceName);

        try
        {
            using var document = JsonDocument.Parse(stream);
            var root = document.RootElement;

            SchemaVersion.Check(root, ReadableSchemaVersions);
            var file = root.Deserialize(PlanJsonContext.Default.PlanFileDto) ?? throw Null();
            var (saved, fromContractTracker) = (sameShip?.Contains(file.ShipId) == true ? file with { ShipId = ship.Id } : file).ToSavedPlan(ship);
            return (saved, Math.Max(file.LastScanNo ?? 0, saved.HighestScanNo), fromContractTracker);
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or PlanException)
        {
            throw new PlanFormatException(sourceName, ex.Message, ex);
        }
    }

    /// <summary>
    /// The plan's ship id alone, before choosing the ship to read it for (T7.2: without a ship in settings.json the start
    /// takes the plan's). Null if the file has none or isn't JSON; <see cref="Read"/> names that problem. The stream is
    /// left open.
    /// </summary>
    public static string? ReadShipId(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        try
        {
            using var document = JsonDocument.Parse(stream);
            return document.RootElement is { ValueKind: JsonValueKind.Object } root
                && root.TryGetProperty("shipId", out var shipId) && shipId.ValueKind == JsonValueKind.String
                ? shipId.GetString()
                : null;
        }
        catch (JsonException)
        {
            // Not this method's to report: the real read follows and says what is wrong with the file.
            return null;
        }
    }

    private static JsonException Null() => new("The file contains null.");

    /// <summary>Writes the plan as indented JSON. The stream is left open.</summary>
    /// <param name="lastScanNo">The last scan number given (D102), kept beside the plan; written as at least the plan's highest.</param>
    /// <param name="fileShipId">
    /// The ship id to write in place of the plan's: the skipped file's id the plan was read under (B21 K1), so the file
    /// keeps naming it. Null: the plan's own.
    /// </param>
    public static void Write(Stream stream, SavedPlan saved, int lastScanNo = 0, string? fileShipId = null)
    {
        ArgumentNullException.ThrowIfNull(stream);

        var file = PlanFileDto.FromSavedPlan(saved, lastScanNo);
        JsonSerializer.Serialize(stream, fileShipId is null ? file : file with { ShipId = fileShipId }, PlanJsonContext.Default.PlanFileDto);
    }
}
