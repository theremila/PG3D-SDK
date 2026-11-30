//Type is in global namespace

internal sealed class SPVCSubscriptionRewardsView : SPViewComponentBase
{
	private enum 丝且丟丆丗一丂且与 : int
	{
		None = 0,
		OnBuy = 1,
		Daily = 2,
		ResubscribeBonus = 3,
		AllDaily = 4,
	}

	[SerializeField]
	private 丝且丟丆丗一丂且与 _rewardsToShow; //Field offset: 0x58
	[SerializeField]
	private ItemListUI itemListUI; //Field offset: 0x60
	[SerializeField]
	private ScrollViewHelper scrollViewHelper; //Field offset: 0x68
	[SerializeField]
	private List<UIRect> rectsToUpdate; //Field offset: 0x70
	[SerializeField]
	private List<GameObject> rewardsContainer; //Field offset: 0x78
	private 丙世丈丂三丂丕与一 丒丁万丂丒丏丁与丈; //Field offset: 0x80
	private UIScrollView 丕七七业丕丗丑丏且; //Field offset: 0x88
	private List<UIDragScrollView> 丐丟丌丁丑丁丆不丁; //Field offset: 0x90

	public SPVCSubscriptionRewardsView() { }

	public virtual void Setup(丌与丁丆丞丂下一丙 三丏丌丁上丟且丁丈) { }

	private void 丈丞丂丈丟丛丛丁丂() { }

	private List<丂七丙丟丛东丄丑丑> 下丆上丗丛丆业丅丑(丝且丟丆丗一丂且与 不丝万丒上丗丟不与) { }

	private void 不且且丕丑丑丟不丛() { }

}
