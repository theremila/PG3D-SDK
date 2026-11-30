namespace Rilisoft;

public class PriceView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UILabel> <>9__12_0; //Field offset: 0x8
		public static Action<GameObject> <>9__12_4; //Field offset: 0x10
		public static Action<GameObject> <>9__12_1; //Field offset: 0x18
		public static Action<UILabel> <>9__12_2; //Field offset: 0x20
		public static Action<GameObject> <>9__13_0; //Field offset: 0x28
		public static Action<UILabel> <>9__13_1; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal void 丅丄专万丈丏丗业丗(UILabel l) { }

		internal void 三上丟丌丂下一丝东(GameObject o) { }

		internal void 下与丑丆丁丟丂三丏(UILabel l) { }

		internal void 不丆七专专丛东世上(GameObject o) { }

		internal void 与丒丏丂专丄丟丑一(UILabel l) { }

		internal void 且丂丗丐七丗且专专(GameObject o) { }

	}

	[CompilerGenerated]
	private sealed class 一下一三世丞东丘丁
	{
		public string text; //Field offset: 0x10

		public 一下一三世丞东丘丁() { }

		internal void 丁不且丈不丒专业丆(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 丏丙丆东丏专丐不不
	{
		public string priceText; //Field offset: 0x10

		public 丏丙丆东丏专丐不不() { }

		internal void 丙丌七丘七三丅三东(UILabel l) { }

	}

	[SerializeField]
	private UISprite _currencySprite; //Field offset: 0x20
	[SerializeField]
	private GameObject[] _disableIfFree; //Field offset: 0x28
	[SerializeField]
	private UILabel _labelFree; //Field offset: 0x30
	[SerializeField]
	private UILabel _labelPrice; //Field offset: 0x38
	[SerializeField]
	private UILabel[] _labelsPrice; //Field offset: 0x40
	[SerializeField]
	private UILabel[] _labelsRealPrice; //Field offset: 0x48
	[SerializeField]
	private GameObject _objCoins; //Field offset: 0x50
	[SerializeField]
	private GameObject _objGems; //Field offset: 0x58
	[CompilerGenerated]
	private Action 丄一一东丐丑世丕丗; //Field offset: 0x60

	public event Action 丄一一东丐丑世丕丗
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public PriceView() { }

	[CompilerGenerated]
	public void add_OnClicked(Action 丞丟丟上七丗不下丐) { }

	private void OnClick() { }

	[CompilerGenerated]
	public void remove_OnClicked(Action 丞丟丟上七丗不下丐) { }

	public void SetPrice(int 丑与世丈专不丕丛丞, bool 丁一且丅东上丏丅丄, string 丝丟世丛丆万丕丒专) { }

	public void SetRealPrice(string 三上上丒东丘丝一丅) { }

	private void 丆丒万三专不丞丟万() { }

	internal void 丐丝丒丛与丑丙丟丑(七丈丂专丐丒丄专东 丑与世丈专不丕丛丞, string 丝丟世丛丆万丕丒专 = null) { }

}
