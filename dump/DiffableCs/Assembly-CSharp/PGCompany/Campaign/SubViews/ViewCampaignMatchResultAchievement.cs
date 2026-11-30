namespace PGCompany.Campaign.SubViews;

internal class ViewCampaignMatchResultAchievement : ViewComponent<丝三丛丑丘丛丌不七>
{
	public enum 丐不七丐丄不丈七七 : int
	{
		None = 0,
		KilledAllMonsters = 1,
		WithoutDamage = 2,
		HardDifficulty = 3,
	}

	[SerializeField]
	private 丐不七丐丄不丈七七 _type; //Field offset: 0x30
	[SerializeField]
	private GameObject _enabledIfGained; //Field offset: 0x38
	[SerializeField]
	private GameObject _enabledIfNotGained; //Field offset: 0x40

	public ViewCampaignMatchResultAchievement() { }

	protected virtual void 一专丘东且丁丕丗丛() { }

	private bool 上与丆丑丈丆七丘丟(丝三丛丑丘丛丌不七 丁与丆丞且丄七下与) { }

}
