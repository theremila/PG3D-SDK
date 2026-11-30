namespace PuppeteerSharp.Messaging;

[JsonConverter(typeof(FlexibleStringEnumConverter), new IL2CPP_TYPE_OBJECT[] {RemoteObjectType::Other (0)})]
internal enum RemoteObjectType : int
{
	Other = 0,
	Object = 1,
	Function = 2,
	Undefined = 3,
	String = 4,
	Number = 5,
	Boolean = 6,
	Symbol = 7,
	Bigint = 8,
}
