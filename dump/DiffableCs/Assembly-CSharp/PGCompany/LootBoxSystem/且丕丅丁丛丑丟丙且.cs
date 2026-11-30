namespace PGCompany.LootBoxSystem;

[JsonObject(MemberSerialization::OptIn (1))]
[丑丗丐丈下丂丑丕与(ConfigId::LootBoxesProviderUniversal (157), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal sealed class 且丕丅丁丛丑丟丙且
{
	[JsonProperty("rd")]
	internal List<丘三丁七丆丂丅丛丒> LootBoxRateDatas; //Field offset: 0x10
	[JsonProperty("id")]
	internal List<世丏业七丄丁东丈丑> LootBoxItemDatas; //Field offset: 0x18
	[JsonProperty("af")]
	internal List<丗丁一丑丕丏丙丂丕> LootBoxAttrFilter; //Field offset: 0x20
	[JsonProperty("am")]
	internal List<一丐不丛丕丂丂丒丑> LootBoxAttrModifier; //Field offset: 0x28

	public 且丕丅丁丛丑丟丙且() { }

}
