namespace PGCompany.Store.MainStore.UI.Components;

internal sealed class SPVCSubscriptionLocalizator : SPViewComponentBase
{
	public enum 不上丞丁丗丟业丞丅 : int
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
	private 不上丞丁丗丟业丞丅 _localizationKey; //Field offset: 0x58
	[SerializeField]
	private UILabel[] _titleLabels; //Field offset: 0x60

	public SPVCSubscriptionLocalizator() { }

	public virtual void Setup(丌与丁丆丞丂下一丙 三丏丌丁上丟且丁丈) { }

	private string 丕下业万三丟下丁丛() { }

	private string 丝丆三且丛业与丐下(不上丞丁丗丟业丞丅 丞丝丒万丄上丒丅丑, 丙世丈丂三丂丕与一 丒丁万丂丒丏丁与丈, 丈丟丘丄万万丑上丅 丛丒且丘七丌丞丆下) { }

}
