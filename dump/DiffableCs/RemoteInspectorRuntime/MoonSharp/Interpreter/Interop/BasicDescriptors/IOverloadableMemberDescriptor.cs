namespace MoonSharp.Interpreter.Interop.BasicDescriptors;

internal interface IOverloadableMemberDescriptor : IMemberDescriptor
{

	public Type ExtensionMethodType
	{
		 get { } //Length: 0
	}

	public ParameterDescriptor[] Parameters
	{
		 get { } //Length: 0
	}

	public string SortDiscriminant
	{
		 get { } //Length: 0
	}

	public Type VarArgsArrayType
	{
		 get { } //Length: 0
	}

	public Type VarArgsElementType
	{
		 get { } //Length: 0
	}

	public DynValue Execute(Script script, object obj, ScriptExecutionContext context, CallbackArguments args) { }

	public Type get_ExtensionMethodType() { }

	public ParameterDescriptor[] get_Parameters() { }

	public string get_SortDiscriminant() { }

	public Type get_VarArgsArrayType() { }

	public Type get_VarArgsElementType() { }

}
