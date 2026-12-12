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

		internal void 丄丟丙丗丙世丂丛世(UILabel l) { }

		internal void 万丌丕丅丙丄业丄丞(GameObject o) { }

		internal void 丈丏丝业丕丕业且丂(UILabel l) { }

		internal void 丑专丐丕东专不七丟(GameObject o) { }

		internal void 世七世丒丈与丟丟丈(GameObject o) { }

		internal void 丛七丌丝不与一丂丛(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 七一万不丁丐与丕三
	{
		public string priceText; //Field offset: 0x10

		public 七一万不丁丐与丕三() { }

		internal void 丗丒与七世丙三世丕(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 丕丞丛丙世丝丁丈丑
	{
		public string text; //Field offset: 0x10

		public 丕丞丛丙世丝丁丈丑() { }

		internal void 七万三丘丕丗上三丐(UILabel l) { }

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
	private Action 丟不丙东下丟丏丒专; //Field offset: 0x60

	public event Action 丟不丙东下丟丏丒专
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public PriceView() { }

	[CompilerGenerated]
	public void add_OnClicked(Action 丞丟丙丅下万丒丙七) { }

	private void OnClick() { }

	[CompilerGenerated]
	public void remove_OnClicked(Action 丞丟丙丅下万丒丙七) { }

	public void SetPrice(int 丈丁不丟丅丙丌丄业, bool 丝不丑三丑丟七且世, string 专丟业丟丄丁丅丘丗) { }

	public void SetRealPrice(string 丘业丑丕丕丅丙与不) { }

	private void 丈不丁丘丕丐丈世下() { }

	internal void 世丑丆丁业专丈丘世(丘丒七万丁丅下且丆 丈丁不丟丅丙丌丄业, string 专丟业丟丄丁丅丘丗 = null) { }

}
