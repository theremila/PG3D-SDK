namespace UnityEngine.Purchasing.LiveContentAdapterService.Models;

[JsonConverter(typeof(StringEnumConverter))]
[Preserve]
internal enum ResourceType : int
{
	File = 1,
	Config = 2,
	All = 3,
}
