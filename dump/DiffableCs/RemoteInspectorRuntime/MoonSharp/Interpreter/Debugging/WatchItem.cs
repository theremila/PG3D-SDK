namespace MoonSharp.Interpreter.Debugging;

internal class WatchItem
{
	[CompilerGenerated]
	private int <Address>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <BasePtr>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private int <RetAddress>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private DynValue <Value>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private SymbolRef <LValue>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <IsError>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private SourceRef <Location>k__BackingField; //Field offset: 0x40

	public int Address
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int BasePtr
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsError
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public SourceRef Location
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SymbolRef LValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int RetAddress
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public DynValue Value
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public WatchItem() { }

	[CompilerGenerated]
	public int get_Address() { }

	[CompilerGenerated]
	public int get_BasePtr() { }

	[CompilerGenerated]
	public bool get_IsError() { }

	[CompilerGenerated]
	public SourceRef get_Location() { }

	[CompilerGenerated]
	public SymbolRef get_LValue() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public int get_RetAddress() { }

	[CompilerGenerated]
	public DynValue get_Value() { }

	[CompilerGenerated]
	public void set_Address(int value) { }

	[CompilerGenerated]
	public void set_BasePtr(int value) { }

	[CompilerGenerated]
	public void set_IsError(bool value) { }

	[CompilerGenerated]
	public void set_Location(SourceRef value) { }

	[CompilerGenerated]
	public void set_LValue(SymbolRef value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_RetAddress(int value) { }

	[CompilerGenerated]
	public void set_Value(DynValue value) { }

	public virtual string ToString() { }

}
