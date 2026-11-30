namespace UnityEngine.Localization.SmartFormat.Utilities;

[Extension]
public static class TimeSpanUtility
{
	internal const TimeSpanFormatOptions AbbreviateAll; //Field offset: 0x0
	internal const TimeSpanFormatOptions LessThanAll; //Field offset: 0x0
	internal const TimeSpanFormatOptions RangeAll; //Field offset: 0x0
	internal const TimeSpanFormatOptions TruncateAll; //Field offset: 0x0
	[CompilerGenerated]
	private static TimeSpanFormatOptions <DefaultFormatOptions>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly TimeSpanFormatOptions <AbsoluteDefaults>k__BackingField; //Field offset: 0x4

	public static TimeSpanFormatOptions AbsoluteDefaults
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	public static TimeSpanFormatOptions DefaultFormatOptions
	{
		[CompilerGenerated]
		 get { } //Length: 77
		[CompilerGenerated]
		 set { } //Length: 82
	}

	private static TimeSpanUtility() { }

	[CompilerGenerated]
	public static TimeSpanFormatOptions get_AbsoluteDefaults() { }

	[CompilerGenerated]
	public static TimeSpanFormatOptions get_DefaultFormatOptions() { }

	[Extension]
	public static TimeSpan Round(TimeSpan fromTime, long intervalTicks) { }

	[CompilerGenerated]
	public static void set_DefaultFormatOptions(TimeSpanFormatOptions value) { }

	[Extension]
	public static string ToTimeString(TimeSpan FromTime, TimeSpanFormatOptions options, TimeTextInfo timeTextInfo) { }

}
