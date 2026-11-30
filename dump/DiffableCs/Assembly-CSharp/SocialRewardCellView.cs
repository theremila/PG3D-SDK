//Type is in global namespace

internal sealed class SocialRewardCellView : PGBehaviour
{
	private class SocialNetSettings
	{
		public string socialNetId; //Field offset: 0x10
		public GameObject icon; //Field offset: 0x18
		public string locKey; //Field offset: 0x20

		public SocialNetSettings() { }

	}

	[CompilerGenerated]
	private sealed class 业丁万一丏下丐丛丈
	{
		public 丈七丐且丞万丐丝丘 cell; //Field offset: 0x10

		public 业丁万一丏下丐丛丈() { }

		internal bool 东丙丘三丕专丟丄一(SocialNetSettings x) { }

	}

	[SerializeField]
	private UILabel label; //Field offset: 0x50
	[SerializeField]
	private ItemListUI itemListUI; //Field offset: 0x58
	[SerializeField]
	private GameObject state_Collected; //Field offset: 0x60
	[SerializeField]
	private GameObject state_NotCollected; //Field offset: 0x68
	[SerializeField]
	private List<GameObject> allIcons; //Field offset: 0x70
	[SerializeField]
	private List<SocialNetSettings> socialNetSettings; //Field offset: 0x78
	private 丈七丐且丞万丐丝丘 业三丁丘七丒专丘专; //Field offset: 0x80

	internal 丈七丐且丞万丐丝丘 丗专丕世七丞丘丙丐
	{
		internal get { } //Length: 8
	}

	public SocialRewardCellView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_GoToSocialNetwork() { }

	internal 丈七丐且丞万丐丝丘 万丕业三丂东七丂丑() { }

	private void 丈丐丙业丒丛丒丁丑(丈七丐且丞万丐丝丘 丐下丝丁丁丏丆万丁) { }

	internal void 三丄丕丟丕三业丞丝() { }

	private SocialNetSettings 丒丛业丘丑丞丁丅七(丈七丐且丞万丐丝丘 丐下丝丁丁丏丆万丁) { }

	internal void 丙一丈丞上万丑业丝(丈七丐且丞万丐丝丘 丐下丝丁丁丏丆万丁) { }

}
