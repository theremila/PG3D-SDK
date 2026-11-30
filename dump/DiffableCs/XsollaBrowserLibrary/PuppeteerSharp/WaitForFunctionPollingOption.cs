namespace PuppeteerSharp;

[JsonConverter(typeof(StringEnumConverter), new IL2CPP_TYPE_OBJECT[] {True})]
internal enum WaitForFunctionPollingOption : int
{
	Raf = 0,
	Mutation = 1,
}
