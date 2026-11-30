namespace BestHTTP.Logger;

public class DefaultLogger : ILogger
{
	[CompilerGenerated]
	private Loglevels <Level>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <FormatVerbose>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <FormatInfo>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <FormatWarn>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <FormatErr>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <FormatEx>k__BackingField; //Field offset: 0x38

	public override string FormatErr
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override string FormatEx
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override string FormatInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override string FormatVerbose
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override string FormatWarn
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override Loglevels Level
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public DefaultLogger() { }

	public override void Error(string division, string err) { }

	public override void Exception(string division, string msg, Exception ex) { }

	[CompilerGenerated]
	public override string get_FormatErr() { }

	[CompilerGenerated]
	public override string get_FormatEx() { }

	[CompilerGenerated]
	public override string get_FormatInfo() { }

	[CompilerGenerated]
	public override string get_FormatVerbose() { }

	[CompilerGenerated]
	public override string get_FormatWarn() { }

	[CompilerGenerated]
	public override Loglevels get_Level() { }

	private string GetFormattedTime() { }

	public override void Information(string division, string info) { }

	[CompilerGenerated]
	public override void set_FormatErr(string value) { }

	[CompilerGenerated]
	public override void set_FormatEx(string value) { }

	[CompilerGenerated]
	public override void set_FormatInfo(string value) { }

	[CompilerGenerated]
	public override void set_FormatVerbose(string value) { }

	[CompilerGenerated]
	public override void set_FormatWarn(string value) { }

	[CompilerGenerated]
	public override void set_Level(Loglevels value) { }

	public override void Verbose(string division, string verb) { }

	public override void Warning(string division, string warn) { }

}
