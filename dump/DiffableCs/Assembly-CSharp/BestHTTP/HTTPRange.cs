namespace BestHTTP;

public sealed class HTTPRange
{
	[CompilerGenerated]
	private int <FirstBytePos>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <LastBytePos>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private int <ContentLength>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsValid>k__BackingField; //Field offset: 0x1C

	public private int ContentLength
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int FirstBytePos
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsValid
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int LastBytePos
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal HTTPRange() { }

	internal HTTPRange(int contentLength) { }

	internal HTTPRange(int firstBytePosition, int lastBytePosition, int contentLength) { }

	[CompilerGenerated]
	public int get_ContentLength() { }

	[CompilerGenerated]
	public int get_FirstBytePos() { }

	[CompilerGenerated]
	public bool get_IsValid() { }

	[CompilerGenerated]
	public int get_LastBytePos() { }

	[CompilerGenerated]
	private void set_ContentLength(int value) { }

	[CompilerGenerated]
	private void set_FirstBytePos(int value) { }

	[CompilerGenerated]
	private void set_IsValid(bool value) { }

	[CompilerGenerated]
	private void set_LastBytePos(int value) { }

	public virtual string ToString() { }

}
