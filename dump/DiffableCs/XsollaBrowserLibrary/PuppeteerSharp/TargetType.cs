namespace PuppeteerSharp;

[JsonConverter(typeof(FlexibleStringEnumConverter), new IL2CPP_TYPE_OBJECT[] {TargetType::Other (0)})]
internal enum TargetType : int
{
	Other = 0,
	Page = 1,
	ServiceWorker = 2,
	Browser = 3,
	BackgroundPage = 4,
	Worker = 5,
	Javascript = 6,
	Network = 7,
	Deprecation = 8,
	Security = 9,
	Recommendation = 10,
	SharedWorker = 11,
	IFrame = 12,
	Rendering = 13,
	Webview = 14,
	Tab = 15,
}
