namespace MoonSharp.Interpreter.Interop;

internal class StandardEnumUserDataDescriptor : DispatchingUserDataDescriptor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Object, Int64> <>9__23_0; //Field offset: 0x8
		public static Func<Int64, Object> <>9__23_1; //Field offset: 0x10
		public static Func<Object, Int64> <>9__23_2; //Field offset: 0x18
		public static Func<Int64, Object> <>9__23_3; //Field offset: 0x20
		public static Func<Object, Int64> <>9__23_4; //Field offset: 0x28
		public static Func<Int64, Object> <>9__23_5; //Field offset: 0x30
		public static Func<Object, Int64> <>9__23_6; //Field offset: 0x38
		public static Func<Int64, Object> <>9__23_7; //Field offset: 0x40
		public static Func<Object, UInt64> <>9__24_0; //Field offset: 0x48
		public static Func<UInt64, Object> <>9__24_1; //Field offset: 0x50
		public static Func<Object, UInt64> <>9__24_2; //Field offset: 0x58
		public static Func<UInt64, Object> <>9__24_3; //Field offset: 0x60
		public static Func<Object, UInt64> <>9__24_4; //Field offset: 0x68
		public static Func<UInt64, Object> <>9__24_5; //Field offset: 0x70
		public static Func<Object, UInt64> <>9__24_6; //Field offset: 0x78
		public static Func<UInt64, Object> <>9__24_7; //Field offset: 0x80
		public static Func<UInt64, UInt64, UInt64> <>9__31_0; //Field offset: 0x88
		public static Func<Int64, Int64, Int64> <>9__31_1; //Field offset: 0x90
		public static Func<UInt64, UInt64, UInt64> <>9__32_0; //Field offset: 0x98
		public static Func<Int64, Int64, Int64> <>9__32_1; //Field offset: 0xA0
		public static Func<UInt64, UInt64, UInt64> <>9__33_0; //Field offset: 0xA8
		public static Func<Int64, Int64, Int64> <>9__33_1; //Field offset: 0xB0
		public static Func<UInt64, UInt64> <>9__34_0; //Field offset: 0xB8
		public static Func<Int64, Int64> <>9__34_1; //Field offset: 0xC0
		public static Func<UInt64, UInt64, DynValue> <>9__35_0; //Field offset: 0xC8
		public static Func<Int64, Int64, DynValue> <>9__35_1; //Field offset: 0xD0
		public static Func<UInt64, UInt64, DynValue> <>9__36_0; //Field offset: 0xD8
		public static Func<Int64, Int64, DynValue> <>9__36_1; //Field offset: 0xE0

		private static <>c() { }

		public <>c() { }

		internal ulong <Callback_And>b__32_0(ulong v1, ulong v2) { }

		internal long <Callback_And>b__32_1(long v1, long v2) { }

		internal ulong <Callback_BwNot>b__34_0(ulong v1) { }

		internal long <Callback_BwNot>b__34_1(long v1) { }

		internal DynValue <Callback_HasAll>b__35_0(ulong v1, ulong v2) { }

		internal DynValue <Callback_HasAll>b__35_1(long v1, long v2) { }

		internal DynValue <Callback_HasAny>b__36_0(ulong v1, ulong v2) { }

		internal DynValue <Callback_HasAny>b__36_1(long v1, long v2) { }

		internal ulong <Callback_Or>b__31_0(ulong v1, ulong v2) { }

		internal long <Callback_Or>b__31_1(long v1, long v2) { }

		internal ulong <Callback_Xor>b__33_0(ulong v1, ulong v2) { }

		internal long <Callback_Xor>b__33_1(long v1, long v2) { }

		internal long <CreateSignedConversionFunctions>b__23_0(object o) { }

		internal object <CreateSignedConversionFunctions>b__23_1(long o) { }

		internal long <CreateSignedConversionFunctions>b__23_2(object o) { }

		internal object <CreateSignedConversionFunctions>b__23_3(long o) { }

		internal long <CreateSignedConversionFunctions>b__23_4(object o) { }

		internal object <CreateSignedConversionFunctions>b__23_5(long o) { }

		internal long <CreateSignedConversionFunctions>b__23_6(object o) { }

		internal object <CreateSignedConversionFunctions>b__23_7(long o) { }

		internal ulong <CreateUnsignedConversionFunctions>b__24_0(object o) { }

		internal object <CreateUnsignedConversionFunctions>b__24_1(ulong o) { }

		internal ulong <CreateUnsignedConversionFunctions>b__24_2(object o) { }

		internal object <CreateUnsignedConversionFunctions>b__24_3(ulong o) { }

		internal ulong <CreateUnsignedConversionFunctions>b__24_4(object o) { }

		internal object <CreateUnsignedConversionFunctions>b__24_5(ulong o) { }

		internal ulong <CreateUnsignedConversionFunctions>b__24_6(object o) { }

		internal object <CreateUnsignedConversionFunctions>b__24_7(ulong o) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public Func<Int64, Int64, Int64> operation; //Field offset: 0x10
		public StandardEnumUserDataDescriptor <>4__this; //Field offset: 0x18

		public <>c__DisplayClass27_0() { }

		internal DynValue <PerformBinaryOperationS>b__0(long v1, long v2) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		public Func<UInt64, UInt64, UInt64> operation; //Field offset: 0x10
		public StandardEnumUserDataDescriptor <>4__this; //Field offset: 0x18

		public <>c__DisplayClass28_0() { }

		internal DynValue <PerformBinaryOperationU>b__0(ulong v1, ulong v2) { }

	}

	[CompilerGenerated]
	private Type <UnderlyingType>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <IsUnsigned>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <IsFlags>k__BackingField; //Field offset: 0x49
	private Func<Object, UInt64> m_EnumToULong; //Field offset: 0x50
	private Func<UInt64, Object> m_ULongToEnum; //Field offset: 0x58
	private Func<Object, Int64> m_EnumToLong; //Field offset: 0x60
	private Func<Int64, Object> m_LongToEnum; //Field offset: 0x68

	public private bool IsFlags
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsUnsigned
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Type UnderlyingType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public StandardEnumUserDataDescriptor(Type enumType, string friendlyName = null, String[] names = null, Object[] values = null, Type underlyingType = null) { }

	private void AddEnumMethod(string name, DynValue dynValue) { }

	internal DynValue Callback_And(ScriptExecutionContext ctx, CallbackArguments args) { }

	internal DynValue Callback_BwNot(ScriptExecutionContext ctx, CallbackArguments args) { }

	internal DynValue Callback_HasAll(ScriptExecutionContext ctx, CallbackArguments args) { }

	internal DynValue Callback_HasAny(ScriptExecutionContext ctx, CallbackArguments args) { }

	internal DynValue Callback_Or(ScriptExecutionContext ctx, CallbackArguments args) { }

	internal DynValue Callback_Xor(ScriptExecutionContext ctx, CallbackArguments args) { }

	private void CreateSignedConversionFunctions() { }

	private void CreateUnsignedConversionFunctions() { }

	private DynValue CreateValueSigned(long value) { }

	private DynValue CreateValueUnsigned(ulong value) { }

	private void FillMemberList(String[] names, Object[] values) { }

	[CompilerGenerated]
	public bool get_IsFlags() { }

	[CompilerGenerated]
	public bool get_IsUnsigned() { }

	[CompilerGenerated]
	public Type get_UnderlyingType() { }

	private long GetValueSigned(DynValue dv) { }

	private ulong GetValueUnsigned(DynValue dv) { }

	public virtual bool IsTypeCompatible(Type type, object obj) { }

	public virtual DynValue MetaIndex(Script script, object obj, string metaname) { }

	private DynValue PerformBinaryOperationS(string funcName, ScriptExecutionContext ctx, CallbackArguments args, Func<Int64, Int64, Int64> operation) { }

	private DynValue PerformBinaryOperationS(string funcName, ScriptExecutionContext ctx, CallbackArguments args, Func<Int64, Int64, DynValue> operation) { }

	private DynValue PerformBinaryOperationU(string funcName, ScriptExecutionContext ctx, CallbackArguments args, Func<UInt64, UInt64, DynValue> operation) { }

	private DynValue PerformBinaryOperationU(string funcName, ScriptExecutionContext ctx, CallbackArguments args, Func<UInt64, UInt64, UInt64> operation) { }

	private DynValue PerformUnaryOperationS(string funcName, ScriptExecutionContext ctx, CallbackArguments args, Func<Int64, Int64> operation) { }

	private DynValue PerformUnaryOperationU(string funcName, ScriptExecutionContext ctx, CallbackArguments args, Func<UInt64, UInt64> operation) { }

	[CompilerGenerated]
	private void set_IsFlags(bool value) { }

	[CompilerGenerated]
	private void set_IsUnsigned(bool value) { }

	[CompilerGenerated]
	private void set_UnderlyingType(Type value) { }

}
