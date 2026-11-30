namespace Rilisoft;

public class FortCraftScrollItemView : MonoBehaviour, 丁丞七丌丟丒业七丑
{
	[CompilerGenerated]
	private sealed class 丆业丑丞丈丈丕丒丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FortCraftScrollItemView <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丆业丑丞丈丈丕丒丝(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丒丁上丕下丘丕丅七
	{
		public FortCraftScrollItemView <>4__this; //Field offset: 0x10
		public Action<Boolean> backHandler; //Field offset: 0x18

		public 丒丁上丕下丘丕丅七() { }

		internal void 丙万丙上三丞丛且丘(bool state) { }

	}

	private FortCraftController 丕业业丝丝丏丆东丄; //Field offset: 0x20
	private bool 丄专丏下丄且万丘下; //Field offset: 0x28
	[SerializeField]
	[七世与丄专丌丁七东]
	private 丐丏丕丕业丁专丙丞 _item; //Field offset: 0x30
	[SerializeField]
	[七世与丄专丌丁七东]
	private 三丆丑与世丐丞丏丆 _slot; //Field offset: 0x38
	private UIWidget 且不丂万丕一丌丐丕; //Field offset: 0x40
	private bool 丄万丄丌业丙丁丙丞; //Field offset: 0x48
	[SerializeField]
	private string localKey; //Field offset: 0x50
	[SerializeField]
	private UILabel _labelName; //Field offset: 0x58
	[SerializeField]
	private UIBasicSprite _texture; //Field offset: 0x60
	[SerializeField]
	private PriceView _btnCraft; //Field offset: 0x68
	[SerializeField]
	private PriceView _btnAskCraft; //Field offset: 0x70
	[SerializeField]
	private PriceView _btnSpeedUp; //Field offset: 0x78
	[SerializeField]
	private PriceView _btnPlace; //Field offset: 0x80
	[SerializeField]
	private PriceView _btnRemove; //Field offset: 0x88
	[SerializeField]
	private PriceView _btnBuy; //Field offset: 0x90
	[SerializeField]
	private PriceView _labelPrice; //Field offset: 0x98
	[SerializeField]
	private FortCraftDetailsController _labelPartPrice; //Field offset: 0xA0
	[SerializeField]
	private GameObject _indicatorSelected; //Field offset: 0xA8
	[SerializeField]
	private GameObject _indicatorBought; //Field offset: 0xB0
	[SerializeField]
	private GameObject _indicatorLocked; //Field offset: 0xB8
	[SerializeField]
	private UILabel _indicatorLockedLabel; //Field offset: 0xC0
	[SerializeField]
	private UILabel _labelPlaced; //Field offset: 0xC8
	[SerializeField]
	private UILabel _labelCrafting; //Field offset: 0xD0
	[SerializeField]
	private UILabel _labelCraftTimer; //Field offset: 0xD8
	[SerializeField]
	private GameObject _objNew; //Field offset: 0xE0
	[SerializeField]
	private GameObject _objBuffDescription; //Field offset: 0xE8
	[SerializeField]
	private TextGroup _labelBuffDescription; //Field offset: 0xF0
	[SerializeField]
	private UILabel _craftTimeLabel; //Field offset: 0xF8
	[SerializeField]
	private GameObject _lockerObject; //Field offset: 0x100
	[SerializeField]
	private UISprite _lockerSprite; //Field offset: 0x108
	[SerializeField]
	private UILabel _lockerPointsLabel; //Field offset: 0x110
	[CompilerGenerated]
	private bool <上丗专丘一丒丙不丘>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private bool <丒丁丈丁丈丁丒下丒>k__BackingField; //Field offset: 0x119

	public override bool 一与丏丄丕丆丂丛且
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	private UIWidget 丂丛丛七丈丌丕业丐
	{
		private get { } //Length: 141
	}

	public override 丐丏丕丕业丁专丙丞 丐丏丕丕业丁专丙丞
	{
		 get { } //Length: 5
	}

	public override bool 丒专专业世业丅与丄
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public 三丆丑与世丐丞丏丆 且世丌上丑万世万不
	{
		 get { } //Length: 4
	}

	private UIBasicSprite 世丟东丗三丐丄三丛
	{
		private get { } //Length: 107
	}

	public FortCraftScrollItemView() { }

	public override 丐丏丕丕业丁专丙丞 get_FortItem() { }

	[CompilerGenerated]
	public override bool get_IsCrafting() { }

	[CompilerGenerated]
	public override bool get_IsSelected() { }

	public 三丆丑与世丐丞丏丆 get_Slot() { }

	public override void Hide() { }

	public override void Kill() { }

	public override void Kill(bool 专丐丝丟万下一且丞) { }

	private void OnApplicationPause(bool 业丕丝丙丗万专丕一) { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public override void set_IsCrafting(bool 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public override void set_IsSelected(bool 丞丟丟上七丗不下丐) { }

	public override void Setup(Transform 世丆七丆丐丝丗七丁, FortCraftController 丌丏与丂不丘专不丛, 丐丏丕丕业丁专丙丞 世丅丐丆丘业丂丒丂, 三丆丑与世丐丞丏丆 丒丝七丂丄与下丕丛) { }

	public override void UpdateView() { }

	private void 丂丌东东丛丐丌三与() { }

	[IteratorStateMachine(typeof(丆业丑丞丈丈丕丒丝))]
	private IEnumerator 丂丝下丐丕丆丌不业() { }

	[CompilerGenerated]
	private bool 丆丄丞丘且丂万且丁(string 丈丞丗丞丞丂世丆丒) { }

	private void 万一丆丆上丄丘专东() { }

	private void 万丄世丌业丏丛丄丁() { }

	private UIBasicSprite 上丁丝三丗且三下上() { }

	private void 上丗丈上丒丐丙丕上() { }

	private void 丌丆丝丏丙下丟丐丁() { }

	private void 丒专丆丕丆丝丛三丅() { }

	private void 丒丙七专七丗万三万() { }

	private void 专一丙七丏不东丕与() { }

	private void 丘丌丆丅万丞丅丁丛() { }

	private UIWidget 业丒一业丙丅丆丙一() { }

	private void 业丗丘丙且三七上丂() { }

	private void 业丕上丒不丝下万丙() { }

	private void 业业丟七丟丒上万不() { }

}
