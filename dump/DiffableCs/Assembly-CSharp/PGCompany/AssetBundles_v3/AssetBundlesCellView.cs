namespace PGCompany.AssetBundles_v3;

internal sealed class AssetBundlesCellView : PGBehaviour
{
	public enum 丛丑丞且与丈丆下丁 : int
	{
		None = 0,
		Normal = 1,
		Paused = 2,
		Downloading = 3,
		IsInQueue = 4,
		Unavailable = 5,
	}

	[SerializeField]
	private GameObject _holder; //Field offset: 0x50
	[SerializeField]
	private GameObject _normalStateContainer; //Field offset: 0x58
	[SerializeField]
	private GameObject _downloadingStateContainer; //Field offset: 0x60
	[SerializeField]
	private GameObject _queueStateContainer; //Field offset: 0x68
	[SerializeField]
	private GameObject _pauseStateContainer; //Field offset: 0x70
	[SerializeField]
	private GameObject _notInternetStateContainer; //Field offset: 0x78
	[SerializeField]
	private UISprite _progressDowmloadingSprite; //Field offset: 0x80
	[SerializeField]
	private UILabel _progressDowmloadingLabel; //Field offset: 0x88
	private 专丟丝且丅东丈一丂 丈七丞丝丞丈东与丝; //Field offset: 0x90
	private 丛丑丞且与丈丆下丁 与业且丘丁丘东丝丐; //Field offset: 0x98
	private 丛丑丞且与丈丆下丁 丄业丝下丗不与世一; //Field offset: 0x9C

	internal 丛丑丞且与丈丆下丁 丌三丞世丂丈不丌专
	{
		internal get { } //Length: 7
	}

	public AssetBundlesCellView() { }

	private void OnDisable() { }

	private void Update() { }

	private void 丑丁七丙丙上丏丒丐() { }

	internal 丛丑丞且与丈丆下丁 丕丂丒丌丅专丅东业() { }

	private void 丕业丙丆丁下与丗东() { }

	internal void 丙一丈丞上万丑业丝(丂七丙丟丛东丄丑丑 丗丞丟业丑丗上丞丛) { }

	internal void 丙一丈丞上万丑业丝(丞与世丑丄丟专丞万 丂丞丁丛且不丛专不) { }

	internal void 丙一丈丞上万丑业丝(专丟丝且丅东丈一丂 丝丆丒丝丁丕七三专) { }

	private void 丙一丈丞上万丑业丝() { }

	private void 丙丙三三与万与丝丝() { }

}
