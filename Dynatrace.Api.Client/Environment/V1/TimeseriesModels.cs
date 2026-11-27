namespace Dynatrace.Api.Client.Environment.V1;

/// <summary>A custom metric registration.</summary>
public sealed class TimeseriesRegistration
{
    /// <summary>Gets or sets <c>displayName</c>.</summary>
    public string? DisplayName { get; set; }

    /// <summary>
    /// Gets or sets <c>unit</c>; it must be one of <see cref="TimeseriesUnitValues"/>.
    /// </summary>
    public string? Unit { get; set; }

    /// <summary>Gets or sets <c>dimensions</c>.</summary>
    public IReadOnlyList<string>? Dimensions { get; set; }

    /// <summary>Gets or sets the technologies, sent as <c>types</c>.</summary>
    public IReadOnlyList<string>? Technologies { get; set; }
}

/// <summary>Units of custom metrics.</summary>
public static class TimeseriesUnitValues
{
    /// <summary><c>Bit(bit)</c>.</summary>
    public const string Bit = "Bit(bit)";

    /// <summary><c>BitPerHour(bit/h)</c>.</summary>
    public const string BitPerHour = "BitPerHour(bit/h)";

    /// <summary><c>BitPerMinute(bit/min)</c>.</summary>
    public const string BitPerMinute = "BitPerMinute(bit/min)";

    /// <summary><c>BitPerSecond(bit/s)</c>.</summary>
    public const string BitPerSecond = "BitPerSecond(bit/s)";

    /// <summary><c>Byte(B)</c>.</summary>
    public const string Byte = "Byte(B)";

    /// <summary><c>BytePerHour(B/h)</c>.</summary>
    public const string BytePerHour = "BytePerHour(B/h)";

    /// <summary><c>BytePerMinute(B/min)</c>.</summary>
    public const string BytePerMinute = "BytePerMinute(B/min)";

    /// <summary><c>BytePerSecond(B/s)</c>.</summary>
    public const string BytePerSecond = "BytePerSecond(B/s)";

    /// <summary><c>Cores</c>.</summary>
    public const string Cores = "Cores";

    /// <summary><c>Count(count)</c>.</summary>
    public const string Count = "Count(count)";

    /// <summary><c>Day(ds)</c>.</summary>
    public const string Day = "Day(ds)";

    /// <summary><c>DecibelMilliWatt(dBm)</c>.</summary>
    public const string DecibelMilliWatt = "DecibelMilliWatt(dBm)";

    /// <summary><c>G</c>.</summary>
    public const string G = "G";

    /// <summary><c>GibiByte(GiB)</c>.</summary>
    public const string GibiByte = "GibiByte(GiB)";

    /// <summary><c>GigaByte(GB)</c>.</summary>
    public const string GigaByte = "GigaByte(GB)";

    /// <summary><c>Hour(hs)</c>.</summary>
    public const string Hour = "Hour(hs)";

    /// <summary><c>KibiByte(KiB)</c>.</summary>
    public const string KibiByte = "KibiByte(KiB)";

    /// <summary><c>KibiBytePerHour(KiB/h)</c>.</summary>
    public const string KibiBytePerHour = "KibiBytePerHour(KiB/h)";

    /// <summary><c>KibiBytePerMinute(KiB/min)</c>.</summary>
    public const string KibiBytePerMinute = "KibiBytePerMinute(KiB/min)";

    /// <summary><c>KibiBytePerSecond(KiB/s)</c>.</summary>
    public const string KibiBytePerSecond = "KibiBytePerSecond(KiB/s)";

    /// <summary><c>KiloByte(kB)</c>.</summary>
    public const string KiloByte = "KiloByte(kB)";

    /// <summary><c>KiloBytePerHour(kB/h)</c>.</summary>
    public const string KiloBytePerHour = "KiloBytePerHour(kB/h)";

    /// <summary><c>KiloBytePerMinute(kB/min)</c>.</summary>
    public const string KiloBytePerMinute = "KiloBytePerMinute(kB/min)";

    /// <summary><c>KiloBytePerSecond(kB/s)</c>.</summary>
    public const string KiloBytePerSecond = "KiloBytePerSecond(kB/s)";

    /// <summary><c>M</c>.</summary>
    public const string M = "M";

    /// <summary><c>MebiByte(MiB)</c>.</summary>
    public const string MebiByte = "MebiByte(MiB)";

    /// <summary><c>MebiBytePerHour(MiB/h)</c>.</summary>
    public const string MebiBytePerHour = "MebiBytePerHour(MiB/h)";

    /// <summary><c>MebiBytePerMinute(MiB/min)</c>.</summary>
    public const string MebiBytePerMinute = "MebiBytePerMinute(MiB/min)";

    /// <summary><c>MebiBytePerSecond(MiB/s)</c>.</summary>
    public const string MebiBytePerSecond = "MebiBytePerSecond(MiB/s)";

    /// <summary><c>MegaByte(MB)</c>.</summary>
    public const string MegaByte = "MegaByte(MB)";

    /// <summary><c>MegaBytePerHour(MB/h)</c>.</summary>
    public const string MegaBytePerHour = "MegaBytePerHour(MB/h)";

    /// <summary><c>MegaBytePerMinute(MB/min)</c>.</summary>
    public const string MegaBytePerMinute = "MegaBytePerMinute(MB/min)";

    /// <summary><c>MegaBytePerSecond(MB/s)</c>.</summary>
    public const string MegaBytePerSecond = "MegaBytePerSecond(MB/s)";

    /// <summary><c>MicroSecond(µs)</c>.</summary>
    public const string MicroSecond = "MicroSecond(µs)";

    /// <summary><c>MilliSecond(ms)</c>.</summary>
    public const string MilliSecond = "MilliSecond(ms)";

    /// <summary><c>MilliSecondPerMinute(ms/min)</c>.</summary>
    public const string MilliSecondPerMinute = "MilliSecondPerMinute(ms/min)";

    /// <summary><c>Minute(mins)</c>.</summary>
    public const string Minute = "Minute(mins)";

    /// <summary><c>Month(mos)</c>.</summary>
    public const string Month = "Month(mos)";

    /// <summary><c>N/A</c>.</summary>
    public const string NotApplicable = "N/A";

    /// <summary><c>NanoSecond(ns)</c>.</summary>
    public const string NanoSecond = "NanoSecond(ns)";

    /// <summary><c>NanoSecondPerMinute(ns/min)</c>.</summary>
    public const string NanoSecondPerMinute = "NanoSecondPerMinute(ns/min)";

    /// <summary><c>PerHour(count/h)</c>.</summary>
    public const string PerHour = "PerHour(count/h)";

    /// <summary><c>PerMinute(count/min)</c>.</summary>
    public const string PerMinute = "PerMinute(count/min)";

    /// <summary><c>PerSecond(count/s)</c>.</summary>
    public const string PerSecond = "PerSecond(count/s)";

    /// <summary><c>Percent(%)</c>.</summary>
    public const string Percent = "Percent(%)";

    /// <summary><c>Pixel(px)</c>.</summary>
    public const string Pixel = "Pixel(px)";

    /// <summary><c>Promille(‰)</c>.</summary>
    public const string Promille = "Promille(‰)";

    /// <summary><c>Ratio</c>.</summary>
    public const string Ratio = "Ratio";

    /// <summary><c>Second(s)</c>.</summary>
    public const string Second = "Second(s)";

    /// <summary><c>State</c>.</summary>
    public const string State = "State";

    /// <summary><c>Unspecified</c>.</summary>
    public const string Unspecified = "Unspecified";

    /// <summary><c>Week(ws)</c>.</summary>
    public const string Week = "Week(ws)";

    /// <summary><c>Year(ys)</c>.</summary>
    public const string Year = "Year(ys)";

    /// <summary><c>k</c>.</summary>
    public const string Kilo = "k";

    /// <summary><c>mCores</c>.</summary>
    public const string MilliCores = "mCores";

    internal static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Bit, BitPerHour, BitPerMinute, BitPerSecond, Byte, BytePerHour, BytePerMinute, BytePerSecond, Cores, Count, Day,
        DecibelMilliWatt, G, GibiByte, GigaByte, Hour, KibiByte, KibiBytePerHour, KibiBytePerMinute, KibiBytePerSecond,
        KiloByte, KiloBytePerHour, KiloBytePerMinute, KiloBytePerSecond, M, MebiByte, MebiBytePerHour, MebiBytePerMinute,
        MebiBytePerSecond, MegaByte, MegaBytePerHour, MegaBytePerMinute, MegaBytePerSecond, MicroSecond, MilliSecond,
        MilliSecondPerMinute, Minute, Month, NotApplicable, NanoSecond, NanoSecondPerMinute, PerHour, PerMinute, PerSecond,
        Percent, Pixel, Promille, Ratio, Second, State, Unspecified, Week, Year, Kilo, MilliCores,
    };
}
