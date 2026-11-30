namespace PuppeteerSharp;

internal class ConsoleMessageLocation : IEquatable<ConsoleMessageLocation>
{
	[CompilerGenerated]
	private string <URL>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<Int32> <LineNumber>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Nullable<Int32> <ColumnNumber>k__BackingField; //Field offset: 0x20

	public Nullable<Int32> ColumnNumber
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<Int32> LineNumber
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public string URL
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ConsoleMessageLocation() { }

	public override bool Equals(ConsoleMessageLocation other) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public Nullable<Int32> get_ColumnNumber() { }

	[CompilerGenerated]
	public Nullable<Int32> get_LineNumber() { }

	[CompilerGenerated]
	public string get_URL() { }

	public virtual int GetHashCode() { }

	[CompilerGenerated]
	public void set_ColumnNumber(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_LineNumber(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_URL(string value) { }

}
