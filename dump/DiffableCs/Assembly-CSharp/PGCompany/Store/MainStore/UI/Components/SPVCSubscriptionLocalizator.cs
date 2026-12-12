namespace PGCompany.Store.MainStore.UI.Components;

internal sealed class SPVCSubscriptionLocalizator : SPViewComponentBase
{
	public enum 丅丕上世专且上七丗 : int
	{
		None = 0,
		InfoTitleKey = 1,
		InfoSubtitleKey = 2,
		StoreTitleKey = 3,
		StoreSubtitleKey = 4,
		DailyTitleKey = 5,
		DailySubtitleKey = 6,
		RewardTitleKey = 7,
		DailyRewardTitleKey = 8,
		NotificationsTitleKey = 9,
	}

	[SerializeField]
	private 丅丕上世专且上七丗 _localizationKey; //Field offset: 0x58
	[SerializeField]
	private UILabel[] _titleLabels; //Field offset: 0x60

	public SPVCSubscriptionLocalizator() { }

	public virtual void Setup(丁万丟丒丒丕一丂丝 丙丁丝丛且丄世丑不) { }

	private string 不且不丑丟丂丅下丐(丅丕上世专且上七丗 丁丑上丌下专丈一丆, 丞不丈万丞丗丏丐专 丈丙丐丞丏丟丁丝丟, 丒且丂丄下丞丟丟丙 丝丟专丁丙业丘丄丘) { }

	private string 与丙且三丈丌丅丛下() { }

}
