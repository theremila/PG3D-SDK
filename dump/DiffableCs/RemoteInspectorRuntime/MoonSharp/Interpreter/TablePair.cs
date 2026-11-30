namespace MoonSharp.Interpreter;

internal struct TablePair
{
	private static TablePair s_NilNode; //Field offset: 0x0
	private DynValue key; //Field offset: 0x0
	private DynValue value; //Field offset: 0x8

	public private DynValue Key
	{
		 get { } //Length: 4
		private set { } //Length: 55
	}

	public static TablePair Nil
	{
		 get { } //Length: 90
	}

	public DynValue Value
	{
		 get { } //Length: 5
		 set { } //Length: 98
	}

	private static TablePair() { }

	public TablePair(DynValue key, DynValue val) { }

	public DynValue get_Key() { }

	public static TablePair get_Nil() { }

	public DynValue get_Value() { }

	private void set_Key(DynValue value) { }

	public void set_Value(DynValue value) { }

}
