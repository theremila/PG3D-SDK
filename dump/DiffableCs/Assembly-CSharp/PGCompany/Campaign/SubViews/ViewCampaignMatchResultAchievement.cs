namespace PGCompany.Campaign.SubViews;

internal class ViewCampaignMatchResultAchievement : ViewComponent<且上丌丄世业专东丈>
{
	public enum 丏三丈丘下不丞丂丕 : int
	{
		None = 0,
		KilledAllMonsters = 1,
		WithoutDamage = 2,
		HardDifficulty = 3,
	}

	[SerializeField]
	private 丏三丈丘下不丞丂丕 _type; //Field offset: 0x30
	[SerializeField]
	private GameObject _enabledIfGained; //Field offset: 0x38
	[SerializeField]
	private GameObject _enabledIfNotGained; //Field offset: 0x40

	public ViewCampaignMatchResultAchievement() { }

	protected virtual void 丒世丕丞丛丂三丒丆() { }

	private bool 丞丛上丏丛丕七丐丞(且上丌丄世业专东丈 丁丝七丟丅丑丁丛丌) { }

}
