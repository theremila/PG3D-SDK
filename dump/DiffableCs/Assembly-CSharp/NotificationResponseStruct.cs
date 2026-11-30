//Type is in global namespace

internal struct NotificationResponseStruct
{
	[JsonProperty("hasNotif")]
	public bool hasNotif; //Field offset: 0x0
	[JsonProperty("counter")]
	public int counter; //Field offset: 0x4
	[JsonProperty("countOnView")]
	public int countOnView; //Field offset: 0x8
	[JsonProperty("isViewd")]
	public bool isViewd; //Field offset: 0xC

}
