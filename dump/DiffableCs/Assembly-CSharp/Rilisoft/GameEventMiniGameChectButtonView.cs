namespace Rilisoft;

public class GameEventMiniGameChectButtonView : MonoBehaviour, 且丈丘丝丗丆业与丌<丕丗东丑丒专丒丆丛, 丏丅丆万七丑东丞世>, 东业与丒丕丌万专一<GameEventMiniGameChectButtonView>
{
	internal enum 丏丅丆万七丑东丞世 : int
	{
		Default = 0,
		Ready = 1,
		Done = 2,
	}

	private 丏丅丆万七丑东丞世 丈丞上专丞丝丆丒丙; //Field offset: 0x20
	[CompilerGenerated]
	private 丕丗东丑丒专丒丆丛 <与丌丄专东业上丐丑>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Action<GameEventMiniGameChectButtonView> 丁丝丟下丐丅丐上丕; //Field offset: 0x30
	[SerializeField]
	private UIBasicSprite _texture; //Field offset: 0x38
	[SerializeField]
	private UILabel _name; //Field offset: 0x40
	[SerializeField]
	private PriceView _spinPrice; //Field offset: 0x48
	[SerializeField]
	private GameObject _default; //Field offset: 0x50
	[SerializeField]
	private GameObject _ready; //Field offset: 0x58
	[SerializeField]
	private GameObject _done; //Field offset: 0x60
	[SerializeField]
	private UILabel _detailsCountLabel; //Field offset: 0x68
	[SerializeField]
	private GameObject _spinAvailable; //Field offset: 0x70

	public override event Action<GameEventMiniGameChectButtonView> 丁丝丟下丐丅丐上丕
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override 丏丅丆万七丑东丞世 丁业三丅丕丆丁丑世
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public private override 丕丗东丑丒专丒丆丛 与丐七与下丞丘丘丐
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public GameEventMiniGameChectButtonView() { }

	[CompilerGenerated]
	public override void add_Clicked(Action<GameEventMiniGameChectButtonView> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public override 丕丗东丑丒专丒丆丛 get_Context() { }

	public override 丏丅丆万七丑东丞世 get_Parameter() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public override void remove_Clicked(Action<GameEventMiniGameChectButtonView> 丞丟丟上七丗不下丐) { }

	public override void set_Parameter(丏丅丆万七丑东丞世 丞丟丟上七丗不下丐) { }

	public override void Setup(丕丗东丑丒专丒丆丛 丁与丆丞且丄七下与, 丏丅丆万七丑东丞世 业丕丆且丞与万上丈) { }

	public void U_Click() { }

	public void U_ShowInfo() { }

	private void 一丄丁七丆丟下丒业(int 且丄丐丄丒丌东丙万) { }

	[CompilerGenerated]
	private void 丁丐七丂丄丌与不丒(丕丗东丑丒专丒丆丛 丞丟丟上七丗不下丐) { }

	private void 三丄丕丟丕三业丞丝() { }

}
