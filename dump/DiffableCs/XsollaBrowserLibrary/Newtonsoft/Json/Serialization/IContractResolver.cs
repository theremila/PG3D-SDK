namespace Newtonsoft.Json.Serialization;

[NullableContext(1)]
internal interface IContractResolver
{

	public JsonContract ResolveContract(Type type) { }

}
