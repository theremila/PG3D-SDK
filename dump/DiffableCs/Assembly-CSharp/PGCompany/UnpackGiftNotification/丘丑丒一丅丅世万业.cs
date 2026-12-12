namespace PGCompany.UnpackGiftNotification;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丘丑丒一丅丅世万业 : IEquatable<丘丑丒一丅丅世万业>
{
	[JsonProperty("id")]
	internal readonly string giftId; //Field offset: 0x10
	[JsonProperty("for")]
	internal readonly int playerId; //Field offset: 0x18
	[JsonProperty("ctime")]
	internal readonly int timeSeconds; //Field offset: 0x1C

	[JsonConstructor]
	internal 丘丑丒一丅丅世万业() { }

	internal 丘丑丒一丅丅世万业(string 且丒东上丂丝丂丒与, int 丙丁丆专丘丆与丌上, int 丂丆丄且专丙七丟丝) { }

	internal 丘丑丒一丅丅世万业(丘丑丒一丅丅世万业 丙丑与丗业丒且丑与) { }

	public override bool Equals(丘丑丒一丅丅世万业 丙丁不下下丅东丄三) { }

	public virtual bool Equals(object 丕世上丌丆丌丑丆且) { }

	public virtual int GetHashCode() { }

	public static bool 且东专丈丐万上与丛(丘丑丒一丅丅世万业 丅丄丆且丑丕七丂丞, 丘丑丒一丅丅世万业 七丅与东与丌与丌丒) { }

	public static bool 丝丛东丅业丁上丏三(丘丑丒一丅丅世万业 丅丄丆且丑丕七丂丞, 丘丑丒一丅丅世万业 七丅与东与丌与丌丒) { }

}
