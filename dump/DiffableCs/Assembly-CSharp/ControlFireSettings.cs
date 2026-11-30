//Type is in global namespace

public class ControlFireSettings : ISerializable
{
	internal 下丌丟上丟业丗丅东 Type; //Field offset: 0x10
	internal 东世丌世下万丆丛丗 Style; //Field offset: 0x14
	internal bool IsSelected; //Field offset: 0x18
	internal bool IsAiming; //Field offset: 0x19
	internal bool IsAutoShooting; //Field offset: 0x1A
	internal 与丗丑丒且丑丏上丞 GameSecondFireButtonMode; //Field offset: 0x1C
	internal bool IsLeftHanded; //Field offset: 0x20

	internal ControlFireSettings() { }

	internal ControlFireSettings(SerializationInfo 世丐丗丙丙丒丒丏丄, StreamingContext 丁与丆丞且丄七下与) { }

	public override void GetObjectData(SerializationInfo 世丐丗丙丙丒丒丏丄, StreamingContext 丁与丆丞且丄七下与) { }

	internal static ControlFireSettings 下专且丄丒万业丛丑(下丌丟上丟业丗丅东 专万丁丌且丌万丟丘) { }

	internal static ControlFireSettings 不不丛丐东丟业万丌(下丌丟上丟业丗丅东 专万丁丌且丌万丟丘, 东世丌世下万丆丛丗 丆丁丛丗丅东丙丟丙 = 0) { }

}
