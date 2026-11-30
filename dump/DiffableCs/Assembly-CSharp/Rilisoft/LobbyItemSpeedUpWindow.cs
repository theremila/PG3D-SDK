namespace Rilisoft;

public class LobbyItemSpeedUpWindow : MonoBehaviour
{
	internal enum 丁丛丙丁世丐七上业 : int
	{
		Dismiss = 0,
		SpeedUp = 1,
		BuyNow = 2,
	}

	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x28
	private 上丝与丘丅丕丄丝一 丙丈不丐丌丁业丐且; //Field offset: 0x30
	private Action<丁丛丙丁世丐七上业, 上丝与丘丅丕丄丝一, 上丝与丘丅丕丄丝一> 丞丄一上下专丒丙且; //Field offset: 0x38
	private 上丝与丘丅丕丄丝一 东丒业万丙丅丅专且; //Field offset: 0x40
	[SerializeField]
	private UILabel _labelSpeedUpItemName; //Field offset: 0x48
	[SerializeField]
	private UILabel _labelSpeedUpTimeLeft; //Field offset: 0x50
	[SerializeField]
	private UIBasicSprite _textureSpeedUpItem; //Field offset: 0x58
	[SerializeField]
	private UILabel _labelBuyItemName; //Field offset: 0x60
	[SerializeField]
	private UIBasicSprite _textureBuyItem; //Field offset: 0x68
	[SerializeField]
	private PriceView _btnSpeedUp; //Field offset: 0x70
	[SerializeField]
	private PriceView _btnBuy; //Field offset: 0x78

	private UIBasicSprite 丁世丕丕丕丈丙丙三
	{
		private get { } //Length: 107
	}

	private UIBasicSprite 丗与丅不丞丕丂东业
	{
		private get { } //Length: 107
	}

	public bool 丟三不丂丝下丆丝丙
	{
		 get { } //Length: 35
	}

	public LobbyItemSpeedUpWindow() { }

	public bool get_IsVisible() { }

	public void Hide() { }

	private void OnApplicationPause(bool 且丞且丄丂东一且丏) { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Show(上丝与丘丅丕丄丝一 不丒一七丘专丟丝丝, 上丝与丘丅丕丄丝一 东丑丅丆专七丕丅丑, Action<丁丛丙丁世丐七上业, 上丝与丘丅丕丄丝一, 上丝与丘丅丕丄丝一> 万专丒丒丈丈丗丘丅) { }

	public void U_Dismiss() { }

	private void Update() { }

	private UIBasicSprite 丅上丏丒丟业丛丒丅() { }

	[CompilerGenerated]
	private void 丆专丁丌丛一东丟业() { }

	private void 丆丞丏与丝丈丑不七(丁丛丙丁世丐七上业 丐丈丗丗丟丟三丅丌) { }

	private UIBasicSprite 丒七东三与丏业专丞() { }

	private void 丒专丆丕丆丝丛三丅() { }

	private void 丘丌丆丅万丞丅丁丛() { }

}
