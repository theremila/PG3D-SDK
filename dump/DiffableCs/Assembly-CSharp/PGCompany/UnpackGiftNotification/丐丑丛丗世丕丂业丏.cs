namespace PGCompany.UnpackGiftNotification;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丐丑丛丗世丕丂业丏
{
	[JsonProperty("d")]
	internal readonly 丝丄东与丐丆丟丘与 notificationData; //Field offset: 0x10
	[JsonProperty("m")]
	internal readonly DateTime deleteMoment; //Field offset: 0x18

	[JsonConstructor]
	internal 丐丑丛丗世丕丂业丏() { }

	internal 丐丑丛丗世丕丂业丏(丝丄东与丐丆丟丘与 丗不专下丒丗丞丝丄, DateTime 丏万丗业丁丒世七丈) { }

}
