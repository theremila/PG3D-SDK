namespace Newtonsoft.Json.Serialization;

internal class CamelCaseNamingStrategy : NamingStrategy
{

	public CamelCaseNamingStrategy() { }

	[NullableContext(1)]
	protected virtual string ResolvePropertyName(string name) { }

}
