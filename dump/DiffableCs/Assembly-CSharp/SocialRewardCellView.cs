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
	private sealed class 丕与东世丒丆丑一丄
	{
		public 丟东不与丆丆丈三丆 cell; //Field offset: 0x10

		public 丕与东世丒丆丑一丄() { }

		internal bool 丒丛丏一丟丅专丁丗(SocialNetSettings x) { }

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
	private 丟东不与丆丆丈三丆 业丙七丙丌丝丐七世; //Field offset: 0x80

	internal 丟东不与丆丆丈三丆 丘丞丞丐万丙东丅丙
	{
		internal get { } //Length: 8
	}

	public SocialRewardCellView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_GoToSocialNetwork() { }

	private void 丑丈丂丁丐丞丑专丒(丟东不与丆丆丈三丆 丗丞丏与万业丘专业) { }

	internal 丟东不与丆丆丈三丆 丑丐丙丙一丟丌丁专() { }

	internal void 丒丁万丄与丕一专丆() { }

	internal void 世丅专与且万丌丗七(丟东不与丆丆丈三丆 丗丞丏与万业丘专业) { }

	private SocialNetSettings 世东丛一丞与专三且(丟东不与丆丆丈三丆 丗丞丏与万业丘专业) { }

}
