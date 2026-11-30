namespace MoonSharp.Interpreter.Compatibility.Frameworks;

internal abstract class FrameworkReflectionBase : FrameworkBase
{

	protected FrameworkReflectionBase() { }

	public virtual Assembly GetAssembly(Type t) { }

	public virtual Type GetBaseType(Type t) { }

	public virtual Attribute[] GetCustomAttributes(Type t, bool inherit) { }

	public virtual Attribute[] GetCustomAttributes(Type t, Type at, bool inherit) { }

	public abstract Type GetTypeInfoFromType(Type t) { }

	public virtual bool IsAbstract(Type t) { }

	public virtual bool IsEnum(Type t) { }

	public virtual bool IsGenericType(Type t) { }

	public virtual bool IsGenericTypeDefinition(Type t) { }

	public virtual bool IsInterface(Type t) { }

	public virtual bool IsNestedPublic(Type t) { }

	public virtual bool IsValueType(Type t) { }

}
