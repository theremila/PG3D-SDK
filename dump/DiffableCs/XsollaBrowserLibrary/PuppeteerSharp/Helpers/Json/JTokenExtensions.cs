namespace PuppeteerSharp.Helpers.Json;

[Extension]
internal static class JTokenExtensions
{

	[Extension]
	public static T ToObject(JToken token, bool camelCase) { }

	[Extension]
	public static T ToObject(JToken token, JsonSerializerSettings jsonSerializerSettings) { }

}
