namespace MoonSharp.Interpreter.Interop;

internal class ArrayMemberDescriptor : ObjectCallbackMemberDescriptor, IWireableDescriptor
{
	private bool m_IsSetter; //Field offset: 0x50

	public ArrayMemberDescriptor(string name, bool isSetter, ParameterDescriptor[] indexerParams) { }

	public ArrayMemberDescriptor(string name, bool isSetter) { }

	private static object ArrayIndexerGet(object arrayObj, ScriptExecutionContext ctx, CallbackArguments args) { }

	private static object ArrayIndexerSet(object arrayObj, ScriptExecutionContext ctx, CallbackArguments args) { }

	private static Int32[] BuildArrayIndices(CallbackArguments args, int count) { }

	public override void PrepareForWiring(Table t) { }

}
