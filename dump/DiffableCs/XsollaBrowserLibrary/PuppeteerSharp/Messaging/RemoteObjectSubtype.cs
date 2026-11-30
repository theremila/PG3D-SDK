namespace PuppeteerSharp.Messaging;

[JsonConverter(typeof(FlexibleStringEnumConverter), new IL2CPP_TYPE_OBJECT[] {RemoteObjectSubtype::Other (0)})]
internal enum RemoteObjectSubtype : int
{
	Other = 0,
	Array = 1,
	Null = 2,
	Node = 3,
	Regexp = 4,
	Date = 5,
	Map = 6,
	Set = 7,
	Weakmap = 8,
	Weakset = 9,
	Iterator = 10,
	Generator = 11,
	Error = 12,
	Proxy = 13,
	Promise = 14,
	Typedarray = 15,
	Arraybuffer = 16,
	Dataview = 17,
}
