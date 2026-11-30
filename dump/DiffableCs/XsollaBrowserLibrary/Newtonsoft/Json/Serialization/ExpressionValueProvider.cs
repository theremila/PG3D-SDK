namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
internal class ExpressionValueProvider : IValueProvider
{
	private readonly MemberInfo _memberInfo; //Field offset: 0x10
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 2})]
	private Func<Object, Object> _getter; //Field offset: 0x18
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 2})]
	private Action<Object, Object> _setter; //Field offset: 0x20

	public ExpressionValueProvider(MemberInfo memberInfo) { }

	public override object GetValue(object target) { }

	public override void SetValue(object target, object value) { }

}
