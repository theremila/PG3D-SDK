namespace PuppeteerSharp;

[JsonConverter(typeof(FlexibleStringEnumConverter), new IL2CPP_TYPE_OBJECT[] {ResourceType::Unknown (-1)})]
internal enum ResourceType : int
{
	Unknown = -1,
	Document = 0,
	StyleSheet = 1,
	Image = 2,
	Media = 3,
	Font = 4,
	Script = 5,
	TextTrack = 6,
	Xhr = 7,
	Fetch = 8,
	EventSource = 9,
	WebSocket = 10,
	Manifest = 11,
	Ping = 12,
	Img = 13,
	Other = 14,
}
