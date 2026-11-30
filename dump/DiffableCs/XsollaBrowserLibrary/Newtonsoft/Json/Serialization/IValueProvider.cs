namespace Newtonsoft.Json.Serialization;

[NullableContext(1)]
internal interface IValueProvider
{

	public object GetValue(object target) { }

	public void SetValue(object target, object value) { }

}
