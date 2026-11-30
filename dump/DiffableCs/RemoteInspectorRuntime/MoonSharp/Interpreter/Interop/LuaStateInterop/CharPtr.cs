namespace MoonSharp.Interpreter.Interop.LuaStateInterop;

[DefaultMember("Item")]
internal class CharPtr
{
	public Char[] chars; //Field offset: 0x10
	public int index; //Field offset: 0x18

	public char Item
	{
		 get { } //Length: 49
		 set { } //Length: 49
	}

	public char Item
	{
		 get { } //Length: 93
		 set { } //Length: 107
	}

	public char Item
	{
		 get { } //Length: 49
		 set { } //Length: 49
	}

	public CharPtr(IntPtr ptr) { }

	public CharPtr(Byte[] bytes) { }

	public CharPtr() { }

	public CharPtr(string str) { }

	public CharPtr(CharPtr ptr) { }

	public CharPtr(CharPtr ptr, int index) { }

	public CharPtr(Char[] chars) { }

	public CharPtr(Char[] chars, int index) { }

	public CharPtr add(int ofs) { }

	public void dec() { }

	public virtual bool Equals(object o) { }

	public char get_Item(int offset) { }

	public char get_Item(uint offset) { }

	public char get_Item(long offset) { }

	public virtual int GetHashCode() { }

	public void inc() { }

	public CharPtr next() { }

	public static CharPtr op_Addition(CharPtr ptr, int offset) { }

	public static CharPtr op_Addition(CharPtr ptr, uint offset) { }

	public static CharPtr op_Addition(CharPtr ptr1, CharPtr ptr2) { }

	public static bool op_Equality(CharPtr ptr1, CharPtr ptr2) { }

	public static bool op_Equality(CharPtr ptr, char ch) { }

	public static bool op_Equality(char ch, CharPtr ptr) { }

	public static bool op_GreaterThan(CharPtr ptr1, CharPtr ptr2) { }

	public static bool op_GreaterThanOrEqual(CharPtr ptr1, CharPtr ptr2) { }

	public static CharPtr op_Implicit(Char[] chars) { }

	public static CharPtr op_Implicit(string str) { }

	public static CharPtr op_Implicit(Byte[] bytes) { }

	public static bool op_Inequality(CharPtr ptr1, CharPtr ptr2) { }

	public static bool op_Inequality(char ch, CharPtr ptr) { }

	public static bool op_Inequality(CharPtr ptr, char ch) { }

	public static bool op_LessThan(CharPtr ptr1, CharPtr ptr2) { }

	public static bool op_LessThanOrEqual(CharPtr ptr1, CharPtr ptr2) { }

	public static int op_Subtraction(CharPtr ptr1, CharPtr ptr2) { }

	public static CharPtr op_Subtraction(CharPtr ptr, uint offset) { }

	public static CharPtr op_Subtraction(CharPtr ptr, int offset) { }

	public CharPtr prev() { }

	public void set_Item(long offset, char value) { }

	public void set_Item(uint offset, char value) { }

	public void set_Item(int offset, char value) { }

	public CharPtr sub(int ofs) { }

	public virtual string ToString() { }

	public string ToString(int length) { }

}
