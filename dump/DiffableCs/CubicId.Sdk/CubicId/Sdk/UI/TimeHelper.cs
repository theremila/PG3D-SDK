namespace CubicId.Sdk.UI;

internal static class TimeHelper
{
	private const string time_days; //Field offset: 0x0
	private const string time_d; //Field offset: 0x0
	private const string time_h; //Field offset: 0x0
	private const string time_m; //Field offset: 0x0
	private const string time_s; //Field offset: 0x0
	private static readonly StringBuilder _cachedStringBuilder; //Field offset: 0x0

	private static TimeHelper() { }

	private static string GetReadableTime(TimeSpan t, LocalizationManager lm) { }

	internal static string TimeStringStandard(double seconds, LocalizationManager localizationManager) { }

}
