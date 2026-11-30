namespace MoonSharp.Interpreter.Interop.StandardDescriptors.HardwiredDescriptors;

internal abstract class HardwiredMethodMemberDescriptor : FunctionMemberDescriptorBase
{

	protected HardwiredMethodMemberDescriptor() { }

	private int CalcArgsCount(Object[] pars) { }

	public virtual DynValue Execute(Script script, object obj, ScriptExecutionContext context, CallbackArguments args) { }

	protected abstract object Invoke(Script script, object obj, Object[] pars, int argscount) { }

}
