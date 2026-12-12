namespace Rilisoft;

public class FortCraftScrollItemView : MonoBehaviour, 丁东丄丁丛丆三与丐
{
	[CompilerGenerated]
	private sealed class 丟丈丐七丈丁丈丛丅
	{
		public FortCraftScrollItemView <>4__this; //Field offset: 0x10
		public Action<Boolean> backHandler; //Field offset: 0x18

		public 丟丈丐七丈丁丈丛丅() { }

		internal void 世一世业丗不丛丝七(bool state) { }

	}

	[CompilerGenerated]
	private sealed class 丟丑丈丒丕丘丛丒上 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丟丑丈丒丕丘丛丒上(int <>1__state) { }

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

	private FortCraftController 丏丈丆丘丁丒不丕万; //Field offset: 0x20
	private bool 丂丘上丞东丐上丙不; //Field offset: 0x28
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private 丐与丘世一一不丁丕 _item; //Field offset: 0x30
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private 丏一七丁丞丈丈丞业 _slot; //Field offset: 0x38
	private UIWidget 丛且丞七丈丑七东业; //Field offset: 0x40
	private bool 丂不丘丁丁丌七丙专; //Field offset: 0x48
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
	private bool <丘与丈丈丁丂丟丐丝>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private bool <丌丗丒丝专丗丟丂丄>k__BackingField; //Field offset: 0x119

	public override bool 丆与且与丌丕专丐丆
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public override bool 丈丈上丟丁与一与丙
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	private UIBasicSprite 丌丕丅丄且丙下且一
	{
		private get { } //Length: 107
	}

	public 丏一七丁丞丈丈丞业 不丙丗丑丞丘丙丒丟
	{
		 get { } //Length: 4
	}

	public override 丐与丘世一一不丁丕 丐与丘世一一不丁丕
	{
		 get { } //Length: 5
	}

	private UIWidget 丟丒下业且丐上丌丂
	{
		private get { } //Length: 141
	}

	public FortCraftScrollItemView() { }

	public override 丐与丘世一一不丁丕 get_FortItem() { }

	[CompilerGenerated]
	public override bool get_IsCrafting() { }

	[CompilerGenerated]
	public override bool get_IsSelected() { }

	public 丏一七丁丞丈丈丞业 get_Slot() { }

	public override void Hide() { }

	public override void Kill() { }

	public override void Kill(bool 丛且丁丆丟丞上与丟) { }

	private void OnApplicationPause(bool 丐与丄丏丑不丐业与) { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public override void set_IsCrafting(bool 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public override void set_IsSelected(bool 丞丟丙丅下万丒丙七) { }

	public override void Setup(Transform 下丑丆丘专丙丌与丆, FortCraftController 丘丘丂世丄万丛丏世, 丐与丘世一一不丁丕 万丙且丕丑丛丕下下, 丏一七丁丞丈丈丞业 丄七丟丐丏丄丄且业) { }

	public override void UpdateView() { }

	private void 丂丅丐专下东东东丌() { }

	private void 丄丐与一丑不丟丟万() { }

	[IteratorStateMachine(typeof(丟丑丈丒丕丘丛丒上))]
	private IEnumerator 下丐东下不丅丛丁世() { }

	private UIWidget 丌丘丞七专丌东世丅() { }

	private void 丏七丌专丞丒东丕丟() { }

	private void 丐一丛世丛且东丞丘() { }

	private UIBasicSprite 丑丁丒专且丐丐三专() { }

	private void 丗与丂丏下专下且丗() { }

	[CompilerGenerated]
	private bool 丗丒丆丕一下丆丛三(string 丛丟丆丅丆丞丟丗丁) { }

	private void 且丛丐上丄且丄不丂() { }

	private void 业一丒丗万丘丑丅且() { }

	private void 丛万世丘丝丕丛丕丆() { }

	private void 东丗丈不一不丁下丒() { }

	private void 东世且丑丏世丏万上() { }

	private void 丝不丙丑丄丄丒丏业() { }

	private void 丟丛下丘世七丄与丆() { }

}
