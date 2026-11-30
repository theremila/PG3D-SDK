namespace WebSocketSharp.Net;

public sealed class Cookie
{
	private static readonly Char[] _reservedCharsForName; //Field offset: 0x0
	private static readonly Char[] _reservedCharsForValue; //Field offset: 0x8
	private string _comment; //Field offset: 0x10
	private Uri _commentUri; //Field offset: 0x18
	private bool _discard; //Field offset: 0x20
	private string _domain; //Field offset: 0x28
	private DateTime _expires; //Field offset: 0x30
	private bool _httpOnly; //Field offset: 0x38
	private string _name; //Field offset: 0x40
	private string _path; //Field offset: 0x48
	private string _port; //Field offset: 0x50
	private Int32[] _ports; //Field offset: 0x58
	private bool _secure; //Field offset: 0x60
	private DateTime _timestamp; //Field offset: 0x68
	private string _value; //Field offset: 0x70
	private int _version; //Field offset: 0x78
	[CompilerGenerated]
	private bool <ExactDomain>k__BackingField; //Field offset: 0x7C

	public string Comment
	{
		 set { } //Length: 56
	}

	public Uri CommentUri
	{
		 set { } //Length: 13
	}

	public bool Discard
	{
		 set { } //Length: 4
	}

	public string Domain
	{
		 get { } //Length: 7
		 set { } //Length: 173
	}

	internal bool ExactDomain
	{
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public bool Expired
	{
		 get { } //Length: 170
	}

	public DateTime Expires
	{
		 get { } //Length: 7
		 set { } //Length: 5
	}

	public bool HttpOnly
	{
		 set { } //Length: 4
	}

	public string Name
	{
		 get { } //Length: 7
		 set { } //Length: 471
	}

	public string Path
	{
		 get { } //Length: 7
		 set { } //Length: 56
	}

	public string Port
	{
		 set { } //Length: 507
	}

	public bool Secure
	{
		 set { } //Length: 4
	}

	public string Value
	{
		 get { } //Length: 7
		 set { } //Length: 512
	}

	public int Version
	{
		 get { } //Length: 6
		 set { } //Length: 131
	}

	private static Cookie() { }

	public Cookie() { }

	public Cookie(string name, string value) { }

	private static bool canSetName(string name, out string message) { }

	private static bool canSetValue(string value, out string message) { }

	public virtual bool Equals(object comparand) { }

	public string get_Domain() { }

	public bool get_Expired() { }

	public DateTime get_Expires() { }

	public string get_Name() { }

	public string get_Path() { }

	public string get_Value() { }

	public int get_Version() { }

	public virtual int GetHashCode() { }

	private static int hash(int i, int j, int k, int l, int m) { }

	public void set_Comment(string value) { }

	public void set_CommentUri(Uri value) { }

	public void set_Discard(bool value) { }

	public void set_Domain(string value) { }

	[CompilerGenerated]
	internal void set_ExactDomain(bool value) { }

	public void set_Expires(DateTime value) { }

	public void set_HttpOnly(bool value) { }

	public void set_Name(string value) { }

	public void set_Path(string value) { }

	public void set_Port(string value) { }

	public void set_Secure(bool value) { }

	public void set_Value(string value) { }

	public void set_Version(int value) { }

	internal string ToRequestString(Uri uri) { }

	public virtual string ToString() { }

	private static bool tryCreatePorts(string value, out Int32[] result, out string parseError) { }

}
