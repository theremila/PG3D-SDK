namespace BestHTTP.SocketIO;

public sealed class HandshakeData
{
	[CompilerGenerated]
	private string <Sid>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private List<String> <Upgrades>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private TimeSpan <PingInterval>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private TimeSpan <PingTimeout>k__BackingField; //Field offset: 0x28

	public private TimeSpan PingInterval
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private TimeSpan PingTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private string Sid
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<String> Upgrades
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public HandshakeData() { }

	private static object Get(Dictionary<String, Object> from, string key) { }

	[CompilerGenerated]
	public TimeSpan get_PingInterval() { }

	[CompilerGenerated]
	public TimeSpan get_PingTimeout() { }

	[CompilerGenerated]
	public string get_Sid() { }

	[CompilerGenerated]
	public List<String> get_Upgrades() { }

	private static int GetInt(Dictionary<String, Object> from, string key) { }

	private static string GetString(Dictionary<String, Object> from, string key) { }

	private static List<String> GetStringList(Dictionary<String, Object> from, string key) { }

	public bool Parse(string str) { }

	[CompilerGenerated]
	private void set_PingInterval(TimeSpan value) { }

	[CompilerGenerated]
	private void set_PingTimeout(TimeSpan value) { }

	[CompilerGenerated]
	private void set_Sid(string value) { }

	[CompilerGenerated]
	private void set_Upgrades(List<String> value) { }

	public virtual string ToString() { }

}
