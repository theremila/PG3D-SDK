//Type is in global namespace

internal sealed class PixelPassSeasonEnd : PGBehaviour
{
	private enum 丕业丒丂丙一丕丘世 : int
	{
		None = 0,
		AllComplete = 1,
		NotCollectd = 2,
		YouCanGet = 3,
		NotCollectdYouCanGet = 4,
	}

	[SerializeField]
	private GameObject dev; //Field offset: 0x50
	[SerializeField]
	private PixelPassView pixelPassView; //Field offset: 0x58
	[SerializeField]
	private GameObject guiHolder; //Field offset: 0x60
	[SerializeField]
	private GameObject buyLevelHolder; //Field offset: 0x68
	[SerializeField]
	private GameObject allCollectedHolder; //Field offset: 0x70
	[SerializeField]
	private GameObject notCollectedHolder; //Field offset: 0x78
	[SerializeField]
	private UIScrollView notCollectedScroll; //Field offset: 0x80
	[SerializeField]
	private ItemListUI notCollectedRewardsList; //Field offset: 0x88
	[SerializeField]
	private GameObject youCanGetHolder; //Field offset: 0x90
	[SerializeField]
	private UIScrollView youCanGetScroll; //Field offset: 0x98
	[SerializeField]
	private ItemListUI youCanGetRewardsList; //Field offset: 0xA0
	[SerializeField]
	private GameObject getPremiumButton; //Field offset: 0xA8
	[SerializeField]
	private GameObject getLevelsButton; //Field offset: 0xB0
	[SerializeField]
	private GameObject maxPixelPass; //Field offset: 0xB8
	[SerializeField]
	private PixelPassSeasonEndBuyLevel buyLevelView; //Field offset: 0xC0
	[SerializeField]
	private PixelPassSeasonEndWarningPanel warningPanel; //Field offset: 0xC8
	[SerializeField]
	private GameObject disableOnOpen; //Field offset: 0xD0
	[SerializeField]
	private List<GameObject> disableListOnOpen; //Field offset: 0xD8
	private 丕丞丙丆专七且丁丝 丈丂丞业丑上丞丑丒; //Field offset: 0xE0
	private IDisposable 丆丆丙丆东丏丑上丗; //Field offset: 0xE8
	private IDisposable 丒专且丛丝丒业丐丈; //Field offset: 0xF0
	private bool 丛丂丕丗丈丝上丁丒; //Field offset: 0xF8

	internal 丕丞丙丆专七且丁丝 丕丌丗丑丅万丗丗且
	{
		internal get { } //Length: 8
	}

	public PixelPassSeasonEnd() { }

	public void HideBuyLevelUI() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ShowBuyLevelUI() { }

	public void U_BuyLevels() { }

	public void U_BuyPremium() { }

	public void U_CloseSeason() { }

	public void U_StoreButton() { }

	public void U_TryCloseSeason() { }

	private void 丁万丁丁丈不丘七专(丈丆丒丑丅下丁丝丛 丅丙与丈专丑丅丝业) { }

	private void 丄丛三丒一丏丐丅七() { }

	private 丕业丒丂丙一丕丘世 丆丄业上丌东业下不() { }

	internal 丕丞丙丆专七且丁丝 下丝丈丂专丗丈丈世() { }

	private void 与丟丝丂三丐丝专丗() { }

	private void 丒丁万丄与丕一专丆() { }

	internal void 世丅专与且万丌丗七(丕丞丙丆专七且丁丝 丄与丞七丐丗丆丘丂) { }

	private void 丙丏丈丁丘万丐丞丂() { }

	private void 丛丙专七丏丄丏专丄() { }

	private void 丛业万东丈丘丈下万(丕业丒丂丙一丕丘世 丞上丄世丌丙丈不丐) { }

}
