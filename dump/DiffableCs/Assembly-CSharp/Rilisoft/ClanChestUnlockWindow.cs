namespace Rilisoft;

public class ClanChestUnlockWindow : MonoBehaviour, 丝丆专丄丂七一丆丟, 丛丘不丐丑丆丒专下
{
	[CompilerGenerated]
	private sealed class 七丌不丑与东丕与丄
	{
		public string chestName; //Field offset: 0x10

		public 七丌不丑与东丕与丄() { }

		internal void 三丒丗丐丘世万丗丏(UILabel l) { }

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
	private bool 丙专下与丐七丂丞下; //Field offset: 0x50
	[CompilerGenerated]
	private Action<Boolean> 丝世丑丝不丝且一丏; //Field offset: 0x58

	public event Action<Boolean> 丝世丑丝不丝且一丏
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	private UIBasicSprite 三丗丘丟三丅丝且丕
	{
		private get { } //Length: 107
	}

	public override bool 丝丈丌丞一丆下丄丑
	{
		 get { } //Length: 35
	}

	public ClanChestUnlockWindow() { }

	[CompilerGenerated]
	public void add_OnHide(Action<Boolean> 丞丟丙丅下万丒丙七) { }

	public override bool get___InterfaceEnabled() { }

	public override void HideWindow() { }

	[CompilerGenerated]
	public void remove_OnHide(Action<Boolean> 丞丟丙丅下万丒丙七) { }

	public void Set(上丈七丟与丛丘丛专 丑且丁世丙下七丏丝) { }

	public override void ShowWindow() { }

	public void U_Confirm() { }

	public void U_Dismiss() { }

	private UIBasicSprite 一与丈丒丈专丅丐专() { }

}
