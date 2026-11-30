namespace PGCompany;

internal static class GrayzoneDetector
{
	private static readonly HashSet<SystemLanguage> GrayzoneLanguages; //Field offset: 0x0
	private const string UnresolvedTimeZoneId; //Field offset: 0x0
	private const string LogPrefix; //Field offset: 0x0
	private static readonly HashSet<String> GrayzoneRegions; //Field offset: 0x8
	private static readonly HashSet<String> GrayzoneTimeZones; //Field offset: 0x10
	private static readonly HashSet<String> GrayzoneWindowsTimeZones; //Field offset: 0x18
	private static Nullable<Boolean> _isGrayzone; //Field offset: 0x20

	internal static bool IsGrayzone
	{
		internal get { } //Length: 1242
	}

	private static GrayzoneDetector() { }

	internal static bool get_IsGrayzone() { }

	private static string GetRegionCode() { }

	private static string GetTimeZoneId() { }

	private static bool HasGrayzoneLanguage() { }

	private static bool HasGrayzoneRegion() { }

	private static bool HasGrayzoneTimeZone() { }

}
