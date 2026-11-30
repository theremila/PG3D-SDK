namespace Microsoft.Extensions.Logging;

public class LoggerFilterRule
{
	[CompilerGenerated]
	private readonly string <ProviderName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <CategoryName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Nullable<LogLevel> <LogLevel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<String, String, LogLevel, Boolean> <Filter>k__BackingField; //Field offset: 0x28

	public string CategoryName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Func<String, String, LogLevel, Boolean> Filter
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Nullable<LogLevel> LogLevel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string ProviderName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[CompilerGenerated]
	public string get_CategoryName() { }

	[CompilerGenerated]
	public Func<String, String, LogLevel, Boolean> get_Filter() { }

	[CompilerGenerated]
	public Nullable<LogLevel> get_LogLevel() { }

	[CompilerGenerated]
	public string get_ProviderName() { }

}
