namespace Rilisoft;

public class ClanChestUnlockWindow : MonoBehaviour, 丂下丌万丆下七下且, 丙且丐不丙丐专世丐
{
	[CompilerGenerated]
	private sealed class 丆上与丆丞三七下七
	{
		public string chestName; //Field offset: 0x10

		public 丆上与丆丞三七下七() { }

		internal void 下且丅丒不三丟一丌(UILabel l) { }

	}

	[SerializeField]
	private UIBasicSprite _chestTexture; //Field offset: 0x20
	[SerializeField]
	private GameObject _coinObject; //Field offset: 0x28
	[SerializeField]
	private GameObject _gemObject; //Field offset: 0x30
	[SerializeField]
	private List<UILabel> _headerLabels; //Field offset: 0x38
	[SerializeField]
	private UILabel _priceLabel; //Field offset: 0x40
	[SerializeField]
	private UITable _priceTable; //Field offset: 0x48
	private bool 丞丗丘丗七丙丐丈丆; //Field offset: 0x50
	[CompilerGenerated]
	private Action<Boolean> 专业专上万世丏丂丘; //Field offset: 0x58

	public event Action<Boolean> 专业专上万世丏丂丘
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override bool 七丆丐丂一业丁与上
	{
		 get { } //Length: 35
	}

	private UIBasicSprite 万万丑世丘丒丐丗世
	{
		private get { } //Length: 107
	}

	public ClanChestUnlockWindow() { }

	[CompilerGenerated]
	public void add_OnHide(Action<Boolean> 丞丟丟上七丗不下丐) { }

	public override bool get___InterfaceEnabled() { }

	public override void HideWindow() { }

	[CompilerGenerated]
	public void remove_OnHide(Action<Boolean> 丞丟丟上七丗不下丐) { }

	public void Set(丅丘东丑丒一丛七丏 丏丆一丌专丁丙东丞) { }

	public override void ShowWindow() { }

	public void U_Confirm() { }

	public void U_Dismiss() { }

	private UIBasicSprite 丌丘丅三丂丐丄丐丄() { }

}
