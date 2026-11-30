namespace PuppeteerSharp.Messaging;

[JsonConverter(typeof(FlexibleStringEnumConverter), new IL2CPP_TYPE_OBJECT[] {FrameDetachedReason::Unknown (-1)})]
internal enum FrameDetachedReason : int
{
	Unknown = -1,
	Remove = 0,
	Swap = 1,
}
