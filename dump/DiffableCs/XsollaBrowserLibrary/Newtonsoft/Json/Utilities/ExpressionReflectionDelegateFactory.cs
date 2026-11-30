namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
internal class ExpressionReflectionDelegateFactory : ReflectionDelegateFactory
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(0)]
		public Type type; //Field offset: 0x0

		public <>c__DisplayClass7_0`1() { }

		[NullableContext(0)]
		internal T <CreateDefaultConstructor>b__0() { }

		[NullableContext(0)]
		internal T <CreateDefaultConstructor>b__1() { }

	}

	[Nullable(0)]
	private class ByRefParameter
	{
		public Expression Value; //Field offset: 0x10
		public ParameterExpression Variable; //Field offset: 0x18
		public bool IsOut; //Field offset: 0x20

		public ByRefParameter(Expression value, ParameterExpression variable, bool isOut) { }

	}

	private static readonly ExpressionReflectionDelegateFactory _instance; //Field offset: 0x0

	internal static ReflectionDelegateFactory Instance
	{
		internal get { } //Length: 78
	}

	private static ExpressionReflectionDelegateFactory() { }

	public ExpressionReflectionDelegateFactory() { }

	private Expression BuildMethodCall(MethodBase method, Type type, ParameterExpression targetParameterExpression, ParameterExpression argsParameterExpression) { }

	public virtual Func<T> CreateDefaultConstructor(Type type) { }

	public virtual Func<T, Object> CreateGet(PropertyInfo propertyInfo) { }

	public virtual Func<T, Object> CreateGet(FieldInfo fieldInfo) { }

	public virtual MethodCall<T, Object> CreateMethodCall(MethodBase method) { }

	public virtual ObjectConstructor<Object> CreateParameterizedConstructor(MethodBase method) { }

	public virtual Action<T, Object> CreateSet(FieldInfo fieldInfo) { }

	public virtual Action<T, Object> CreateSet(PropertyInfo propertyInfo) { }

	private Expression EnsureCastExpression(Expression expression, Type targetType, bool allowWidening = false) { }

	internal static ReflectionDelegateFactory get_Instance() { }

}
