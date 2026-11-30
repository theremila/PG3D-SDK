namespace PGCompany.DataObjects;

[JsonObject(MemberSerialization::OptIn (1))]
internal class 丆丅丌丒丐丒丕专丁
{
	[JsonProperty("a")]
	internal bool Active; //Field offset: 0x10
	[JsonProperty("p")]
	internal List<Int32> SpinPrice; //Field offset: 0x18
	[JsonProperty("c")]
	internal List<Int32> SpinCoinsCompensation; //Field offset: 0x20
	[JsonProperty("v")]
	internal int Version; //Field offset: 0x28

	public 丆丅丌丒丐丒丕专丁() { }

}
