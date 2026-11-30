namespace Sentry;

[Nullable(0)]
[NullableContext(2)]
public class SentryMonitorOptions : ISentryJsonSerializable
{
	[Nullable(1)]
	private static readonly Regex ValidCrontab; //Field offset: 0x0
	private SentryMonitorScheduleType _type; //Field offset: 0x10
	private string _crontab; //Field offset: 0x18
	private Nullable<Int32> _interval; //Field offset: 0x20
	private Nullable<SentryMonitorInterval> _unit; //Field offset: 0x28
	[CompilerGenerated]
	private Nullable<TimeSpan> <CheckInMargin>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Nullable<TimeSpan> <MaxRuntime>k__BackingField; //Field offset: 0x40
	private Nullable<Int32> _failureIssueThreshold; //Field offset: 0x50
	private Nullable<Int32> _recoveryThreshold; //Field offset: 0x58
	[CompilerGenerated]
	private string <TimeZone>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private string <Owner>k__BackingField; //Field offset: 0x68

	public Nullable<TimeSpan> CheckInMargin
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public Nullable<Int32> FailureIssueThreshold
	{
		 get { } //Length: 5
	}

	public Nullable<TimeSpan> MaxRuntime
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public string Owner
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Nullable<Int32> RecoveryThreshold
	{
		 get { } //Length: 5
	}

	public string TimeZone
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static SentryMonitorOptions() { }

	internal SentryMonitorOptions() { }

	[CompilerGenerated]
	public Nullable<TimeSpan> get_CheckInMargin() { }

	public Nullable<Int32> get_FailureIssueThreshold() { }

	[CompilerGenerated]
	public Nullable<TimeSpan> get_MaxRuntime() { }

	[CompilerGenerated]
	public string get_Owner() { }

	public Nullable<Int32> get_RecoveryThreshold() { }

	[CompilerGenerated]
	public string get_TimeZone() { }

	[NullableContext(1)]
	private static string TypeToString(SentryMonitorScheduleType type) { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}
