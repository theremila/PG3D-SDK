//Type is in global namespace

internal sealed class PixelPassSeasonEnd : PGBehaviour
{
	private enum 丂七丗丑且丙三丄七 : int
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
	private 丒丏专下一丅丆上丐 丗丄丅丛与下丑丛丆; //Field offset: 0xE0
	private IDisposable 丁丌业丌万丌丗丗丑; //Field offset: 0xE8
	private IDisposable 世东上七上丌不不丄; //Field offset: 0xF0
	private bool 业丗丞丛万丈丕三丝; //Field offset: 0xF8

	internal 丒丏专下一丅丆上丐 丝业一丁丗丆丘丌下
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

	private void 丄不上三一一业丈丄() { }

	private void 丅一丌丈丅丗一业丏(丝万丗丆丂丐丂丏丟 上东丄世丂丁七丈丝) { }

	private void 三丄丕丟丕三业丞丝() { }

	private void 三丒丌万丕丌丂丞且(丂七丗丑且丙三丄七 丝且专丌丙七丌不丑) { }

	private 丂七丗丑且丙三丄七 上丐丁丕一丑与三三() { }

	private void 丌三丅世且东丕丏一() { }

	private void 与丌丞丆七三丑且丟() { }

	internal 丒丏专下一丅丆上丐 丕丒专丄且七丁丞丛() { }

	internal void 丙一丈丞上万丑业丝(丒丏专下一丅丆上丐 丞东万业且业丙丂丒) { }

	private void 丟丈业丄不丟丘与丅() { }

}
