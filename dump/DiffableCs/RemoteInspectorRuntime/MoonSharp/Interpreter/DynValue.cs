namespace MoonSharp.Interpreter;

internal sealed class DynValue
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DynValue, Boolean> <>9__54_0; //Field offset: 0x8
		public static Func<DynValue, String> <>9__77_0; //Field offset: 0x10
		public static Func<DynValue, String> <>9__78_0; //Field offset: 0x18
		public static Func<DynValue, String> <>9__79_0; //Field offset: 0x20
		public static Func<DynValue, String> <>9__79_1; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal bool <NewTupleNested>b__54_0(DynValue v) { }

		internal string <ToDebugPrintString>b__78_0(DynValue t) { }

		internal string <ToPrintString>b__77_0(DynValue t) { }

		internal string <ToString>b__79_0(DynValue t) { }

		internal string <ToString>b__79_1(DynValue t) { }

	}

	private static int s_RefIDCounter; //Field offset: 0x0
	[CompilerGenerated]
	private static DynValue <Void>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static DynValue <Nil>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static DynValue <True>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static DynValue <False>k__BackingField; //Field offset: 0x20
	private int m_RefID; //Field offset: 0x10
	private int m_HashCode; //Field offset: 0x14
	private bool m_ReadOnly; //Field offset: 0x18
	private double m_Number; //Field offset: 0x20
	private object m_Object; //Field offset: 0x28
	private DataType m_Type; //Field offset: 0x30

	public bool Boolean
	{
		 get { } //Length: 22
	}

	public CallbackFunction Callback
	{
		 get { } //Length: 68
	}

	public Coroutine Coroutine
	{
		 get { } //Length: 114
	}

	public private static DynValue False
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 110
	}

	public Closure Function
	{
		 get { } //Length: 114
	}

	public private static DynValue Nil
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 110
	}

	public double Number
	{
		 get { } //Length: 6
	}

	public bool ReadOnly
	{
		 get { } //Length: 5
	}

	public int ReferenceID
	{
		 get { } //Length: 4
	}

	public string String
	{
		 get { } //Length: 26
	}

	public Table Table
	{
		 get { } //Length: 114
	}

	public TailCallData TailCallData
	{
		 get { } //Length: 114
	}

	public private static DynValue True
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 110
	}

	public DynValue[] Tuple
	{
		 get { } //Length: 58
	}

	public DataType Type
	{
		 get { } //Length: 4
	}

	public UserData UserData
	{
		 get { } //Length: 114
	}

	public private static DynValue Void
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 110
	}

	public YieldRequest YieldRequest
	{
		 get { } //Length: 114
	}

	private static DynValue() { }

	public DynValue() { }

	public DynValue AsReadOnly() { }

	public void Assign(DynValue value) { }

	internal void AssignNumber(double num) { }

	public bool CastToBool() { }

	public Nullable<Double> CastToNumber() { }

	public string CastToString() { }

	public DynValue CheckType(string funcName, DataType desiredType, int argNum = -1, TypeValidationFlags flags = 2) { }

	public T CheckUserDataType(string funcName, int argNum = -1, TypeValidationFlags flags = 2) { }

	public DynValue Clone(bool readOnly) { }

	public DynValue Clone() { }

	public DynValue CloneAsWritable() { }

	public virtual bool Equals(object obj) { }

	public static DynValue FromObject(Script script, object obj) { }

	public bool get_Boolean() { }

	public CallbackFunction get_Callback() { }

	public Coroutine get_Coroutine() { }

	[CompilerGenerated]
	public static DynValue get_False() { }

	public Closure get_Function() { }

	[CompilerGenerated]
	public static DynValue get_Nil() { }

	public double get_Number() { }

	public bool get_ReadOnly() { }

	public int get_ReferenceID() { }

	public string get_String() { }

	public Table get_Table() { }

	public TailCallData get_TailCallData() { }

	[CompilerGenerated]
	public static DynValue get_True() { }

	public DynValue[] get_Tuple() { }

	public DataType get_Type() { }

	public UserData get_UserData() { }

	[CompilerGenerated]
	public static DynValue get_Void() { }

	public YieldRequest get_YieldRequest() { }

	public IScriptPrivateResource GetAsPrivateResource() { }

	public virtual int GetHashCode() { }

	public DynValue GetLength() { }

	public bool IsNil() { }

	public bool IsNilOrNan() { }

	public bool IsNotNil() { }

	public bool IsNotVoid() { }

	public bool IsVoid() { }

	public static DynValue NewBoolean(bool v) { }

	public static DynValue NewCallback(Func<ScriptExecutionContext, CallbackArguments, DynValue> callBack, string name = null) { }

	public static DynValue NewCallback(CallbackFunction function) { }

	public static DynValue NewClosure(Closure function) { }

	public static DynValue NewCoroutine(Coroutine coroutine) { }

	internal static DynValue NewForcedYieldReq() { }

	public static DynValue NewNil() { }

	public static DynValue NewNumber(double num) { }

	public static DynValue NewPrimeTable() { }

	public static DynValue NewString(string format, Object[] args) { }

	public static DynValue NewString(StringBuilder sb) { }

	public static DynValue NewString(string str) { }

	public static DynValue NewTable(Script script) { }

	public static DynValue NewTable(Table table) { }

	public static DynValue NewTable(Script script, DynValue[] arrayValues) { }

	public static DynValue NewTailCallReq(DynValue tailFn, DynValue[] args) { }

	public static DynValue NewTailCallReq(TailCallData tailCallData) { }

	public static DynValue NewTuple(DynValue[] values) { }

	public static DynValue NewTupleNested(DynValue[] values) { }

	public static DynValue NewUserData(UserData userData) { }

	public static DynValue NewYieldReq(DynValue[] args) { }

	[CompilerGenerated]
	private static void set_False(DynValue value) { }

	[CompilerGenerated]
	private static void set_Nil(DynValue value) { }

	[CompilerGenerated]
	private static void set_True(DynValue value) { }

	[CompilerGenerated]
	private static void set_Void(DynValue value) { }

	public string ToDebugPrintString() { }

	public object ToObject() { }

	public object ToObject(Type desiredType) { }

	public T ToObject() { }

	public string ToPrintString() { }

	public DynValue ToScalar() { }

	public virtual string ToString() { }

}
