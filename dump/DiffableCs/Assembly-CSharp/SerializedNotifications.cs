//Type is in global namespace

internal class SerializedNotifications
{
	[JsonProperty("dictionary")]
	internal Dictionary<ClanNotificationType, NotificationResponseStruct> notificationFlags; //Field offset: 0x10

	public SerializedNotifications() { }

}
