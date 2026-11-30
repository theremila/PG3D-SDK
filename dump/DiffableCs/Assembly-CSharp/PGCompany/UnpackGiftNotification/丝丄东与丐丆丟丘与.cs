namespace PGCompany.UnpackGiftNotification;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丝丄东与丐丆丟丘与 : IEquatable<丝丄东与丐丆丟丘与>
{
	[JsonProperty("id")]
	internal readonly string giftId; //Field offset: 0x10
	[JsonProperty("for")]
	internal readonly int playerId; //Field offset: 0x18
	[JsonProperty("ctime")]
	internal readonly int timeSeconds; //Field offset: 0x1C

	[JsonConstructor]
	internal 丝丄东与丐丆丟丘与() { }

	internal 丝丄东与丐丆丟丘与(string 丐不东丒丁一丆丅丙, int 丞丘下三丗且七丄丏, int 丛丏丄下丗与丞丅世) { }

	internal 丝丄东与丐丆丟丘与(丝丄东与丐丆丟丘与 丐丌业丏丝上与专七) { }

	public override bool Equals(丝丄东与丐丆丟丘与 东丙丘丘万七且专丗) { }

	public virtual bool Equals(object 且丄丐丄丒丌东丙万) { }

	public virtual int GetHashCode() { }

	public static bool 专丛丌专丁丙丟世丙(丝丄东与丐丆丟丘与 万丟一专一下与下下, 丝丄东与丐丆丟丘与 业万丑东不丗丆下七) { }

	public static bool 丙七东业丕一丙世世(丝丄东与丐丆丟丘与 万丟一专一下与下下, 丝丄东与丐丆丟丘与 业万丑东不丗丆下七) { }

}
