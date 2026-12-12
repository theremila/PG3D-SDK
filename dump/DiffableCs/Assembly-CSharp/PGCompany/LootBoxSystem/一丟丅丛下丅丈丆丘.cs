namespace PGCompany.LootBoxSystem;

[JsonObject(MemberSerialization::OptIn (1))]
[一七七丙丕丘丏东下(ConfigId::LootBoxesProviderUniversal (157), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 一丟丅丛下丅丈丆丘
{
	[JsonProperty("rd")]
	internal List<丅丗丏一与丁东丄丁> LootBoxRateDatas; //Field offset: 0x10
	[JsonProperty("id")]
	internal List<一丒丛丅不三丆七丗> LootBoxItemDatas; //Field offset: 0x18
	[JsonProperty("af")]
	internal List<丝丑丏丟丐丁丌不与> LootBoxAttrFilter; //Field offset: 0x20
	[JsonProperty("am")]
	internal List<丌丆与丑一丏世三且> LootBoxAttrModifier; //Field offset: 0x28

	public 一丟丅丛下丅丈丆丘() { }

}
