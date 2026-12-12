//Type is in global namespace

internal sealed class SPVCSubscriptionRewardsView : SPViewComponentBase
{
	private enum 丝丈世与丄丝丐不丅 : int
	{
		None = 0,
		OnBuy = 1,
		Daily = 2,
		ResubscribeBonus = 3,
		AllDaily = 4,
	}

	[SerializeField]
	private 丝丈世与丄丝丐不丅 _rewardsToShow; //Field offset: 0x58
	[SerializeField]
	private ItemListUI itemListUI; //Field offset: 0x60
	[SerializeField]
	private ScrollViewHelper scrollViewHelper; //Field offset: 0x68
	[SerializeField]
	private List<UIRect> rectsToUpdate; //Field offset: 0x70
	[SerializeField]
	private List<GameObject> rewardsContainer; //Field offset: 0x78
	private 丞不丈万丞丗丏丐专 丈丙丐丞丏丟丁丝丟; //Field offset: 0x80
	private UIScrollView 且丄丗丏丅丗万丌丙; //Field offset: 0x88
	private List<UIDragScrollView> 丞丌丆丂丆一丄丟丝; //Field offset: 0x90

	public SPVCSubscriptionRewardsView() { }

	public virtual void Setup(丁万丟丒丒丕一丂丝 丙丁丝丛且丄世丑不) { }

	private List<上丕丂业丈丐七丆上> 丂丈丙丘世丄一丞丈(丝丈世与丄丝丐不丅 丅下丒丘丕上丟世三) { }

	private void 上丄不丌丈一丅丟丁() { }

	private void 下丛丙丑丌丏业业三() { }

}
