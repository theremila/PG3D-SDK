namespace Firebase.AppCheck;

public struct AppCheckToken
{
	internal static readonly DateTime s_unixEpoch; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <Token>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private DateTime <ExpireTime>k__BackingField; //Field offset: 0x8

	public DateTime ExpireTime
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	internal long ExpireTimeMs
	{
		internal get { } //Length: 208
	}

	public string Token
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static AppCheckToken() { }

	internal static AppCheckToken FromAppCheckTokenInternal(AppCheckTokenInternal tokenInternal) { }

	[CompilerGenerated]
	[IsReadOnly]
	public DateTime get_ExpireTime() { }

	internal long get_ExpireTimeMs() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Token() { }

	[CompilerGenerated]
	public void set_ExpireTime(DateTime value) { }

	[CompilerGenerated]
	public void set_Token(string value) { }

}
