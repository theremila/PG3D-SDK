namespace MoonSharp.Interpreter.Compatibility.Frameworks;

internal abstract class FrameworkClrBase : FrameworkReflectionBase
{
	private BindingFlags BINDINGFLAGS_MEMBER; //Field offset: 0x10
	private BindingFlags BINDINGFLAGS_INNERCLASS; //Field offset: 0x14

	protected FrameworkClrBase() { }

	public virtual MethodInfo GetAddMethod(EventInfo ei) { }

	public virtual Type[] GetAssemblyTypes(Assembly asm) { }

	public virtual ConstructorInfo[] GetConstructors(Type type) { }

	public virtual EventInfo[] GetEvents(Type type) { }

	public virtual FieldInfo[] GetFields(Type type) { }

	public virtual Type[] GetGenericArguments(Type type) { }

	public virtual MethodInfo GetGetMethod(PropertyInfo pi) { }

	public virtual Type[] GetInterfaces(Type t) { }

	public virtual MethodInfo GetMethod(Type type, string name) { }

	public virtual MethodInfo GetMethod(Type resourcesType, string name, Type[] types) { }

	public virtual MethodInfo[] GetMethods(Type type) { }

	public virtual Type[] GetNestedTypes(Type type) { }

	public virtual PropertyInfo[] GetProperties(Type type) { }

	public virtual PropertyInfo GetProperty(Type type, string name) { }

	public virtual MethodInfo GetRemoveMethod(EventInfo ei) { }

	public virtual MethodInfo GetSetMethod(PropertyInfo pi) { }

	public virtual bool IsAssignableFrom(Type current, Type toCompare) { }

	public virtual bool IsInstanceOfType(Type t, object o) { }

}
