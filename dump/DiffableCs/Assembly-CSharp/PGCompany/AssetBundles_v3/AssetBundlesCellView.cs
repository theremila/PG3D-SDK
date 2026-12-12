namespace PGCompany.AssetBundles_v3;

internal sealed class AssetBundlesCellView : PGBehaviour
{
	public enum 万丂丆丟上丁业丌三 : int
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
	private 丝丁丐世上丟下丁丙 万一东业丒丒上与丂; //Field offset: 0x90
	private 万丂丆丟上丁业丌三 丐丗丙丅万不万丛丑; //Field offset: 0x98
	private 万丂丆丟上丁业丌三 世丙且丐丏丑丟丄丟; //Field offset: 0x9C

	internal 万丂丆丟上丁业丌三 丏丏丁不下专且丆东
	{
		internal get { } //Length: 7
	}

	public AssetBundlesCellView() { }

	private void OnDisable() { }

	private void Update() { }

	private void 一丟丑丛丕丞丏专且() { }

	private void 丏丆丒丘三丑丙不丑() { }

	internal 万丂丆丟上丁业丌三 专业一丄丅丌丑丄丏() { }

	internal void 世丅专与且万丌丗七(上丕丂业丈丐七丆上 丗下一东丒丟丙七东) { }

	internal void 世丅专与且万丌丗七(丂丌丁丏七丒丁丆世 丁上业丅七不丈一业) { }

	internal void 世丅专与且万丌丗七(丝丁丐世上丟下丁丙 丅丒丅丆上不丄与万) { }

	private void 世丅专与且万丌丗七() { }

	private void 东三丛一不丘三丈丞() { }

}
