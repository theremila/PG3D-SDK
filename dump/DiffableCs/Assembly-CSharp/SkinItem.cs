//Type is in global namespace

public class SkinItem : ScriptableObject
{
	internal enum 不丂丁丁丕丞丝一下 : int
	{
		SkinsCategoryMale = 1100,
		SkinsCategoryFamele = 1200,
		SkinsCategorySpecial = 1300,
		SkinsCategoryPremium = 1400,
		LeagueSkinsCategory = 2200,
	}

	public Texture2D skinTexture; //Field offset: 0x18
	public int price; //Field offset: 0x20
	public string currency; //Field offset: 0x28
	public string localizeKey; //Field offset: 0x30
	public 不丂丁丁丕丞丝一下 category; //Field offset: 0x38
	public RatingLeague currentLeague; //Field offset: 0x3C

	public SkinItem() { }

}
