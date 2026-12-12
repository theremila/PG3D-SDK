//Type is in global namespace

public class GiftHUDItem : MonoBehaviour, 丈世丒与丂上丂丞丛
{
	[CompilerGenerated]
	private sealed class 丌丐东丛丁万专丅不 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public GiftHUDItem <>4__this; //Field offset: 0x28
		private float delay; //Field offset: 0x30
		public float <>3__delay; //Field offset: 0x34
		private float animTime; //Field offset: 0x38
		public float <>3__animTime; //Field offset: 0x3C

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
		public 丌丐东丛丁万专丅不(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 世上上世丟丐业丟丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GiftHUDItem <>4__this; //Field offset: 0x20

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
		public 世上上世丟丐业丟丂(int <>1__state) { }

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

	private static HashSet<GiftCategoryType> 丘万丌丕丏丛丙丕丑; //Field offset: 0x0
	private IDisposable 专上业且专丐专一丄; //Field offset: 0x20
	private 且丁三且专丛丐丅丆 丏丙丏七万不丟丙世; //Field offset: 0x28
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private SlotInfo _slotInfo; //Field offset: 0x30
	public BoxCollider colliderForDrag; //Field offset: 0x38
	[SerializeField]
	private GameObject CommonSprite; //Field offset: 0x40
	[SerializeField]
	private GameObject EpicPartSprite; //Field offset: 0x48
	[SerializeField]
	private GameObject EpicSprite; //Field offset: 0x50
	public bool isInfo; //Field offset: 0x58
	public UILabel lbInfoGift; //Field offset: 0x60
	[SerializeField]
	private GameObject LegendaryPartSprite; //Field offset: 0x68
	[SerializeField]
	private GameObject LegendarySprite; //Field offset: 0x70
	[SerializeField]
	private GameObject MythicPartSprite; //Field offset: 0x78
	[SerializeField]
	private GameObject MythicSprite; //Field offset: 0x80
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private string nameAndCountGift; //Field offset: 0x88
	public UILabel[] nameGift; //Field offset: 0x90
	private Vector3 丗丏世丝下东丟丛上; //Field offset: 0x98
	public GameObject parentForSkin; //Field offset: 0xA8
	public GameObject PartIndicator; //Field offset: 0xB0
	public UILabel PartsCountLabel; //Field offset: 0xB8
	public UISprite PartSprite; //Field offset: 0xC0
	public GameObject UpgradeCellAnimationParticles; //Field offset: 0xC8
	public CountingLabel IconCountLabel; //Field offset: 0xD0
	public CountingLabel VIPCountLabel; //Field offset: 0xD8
	public UISprite coinIcon; //Field offset: 0xE0
	public UISprite gemIcon; //Field offset: 0xE8
	public GameObject crownIcon; //Field offset: 0xF0
	[SerializeField]
	private GameObject RarePartSprite; //Field offset: 0xF8
	[SerializeField]
	private GameObject RareSprite; //Field offset: 0x100
	private Vector3 且丌下丛下七丁上丘; //Field offset: 0x108
	public Shader shaderForSkin; //Field offset: 0x118
	public Material[] UpgradeCellAnimMaterials; //Field offset: 0x120
	private Transform 丑丕且与丐丟丛丘三; //Field offset: 0x128
	public UISprite sprIcon; //Field offset: 0x130
	[SerializeField]
	private UIBasicSprite textureIcon; //Field offset: 0x138
	[SerializeField]
	private GameObject UncommonPartSprite; //Field offset: 0x140
	[SerializeField]
	private GameObject UncommonSprite; //Field offset: 0x148
	private int 丗业与与丞与下东丒; //Field offset: 0x150
	private bool 丛与万丈一丘丟丌丙; //Field offset: 0x154
	private GiftCategoryType 丆专丟专丕丈丗丟一; //Field offset: 0x158

	public override GiftCategoryType 七丞丗丁三业丐东丈
	{
		 get { } //Length: 7
	}

	public override int 丈丛丁丌丘丟且丄丙
	{
		 get { } //Length: 26
	}

	internal SlotInfo 不下与三东丌一业三
	{
		internal get { } //Length: 5
	}

	internal UIBasicSprite 丒丟丑丐丏丟三丗丅
	{
		internal get { } //Length: 119
	}

	private static GiftHUDItem() { }

	public GiftHUDItem() { }

	private void Awake() { }

	public override GiftCategoryType get_GiftCategoryType() { }

	public override int get_PositionInScroll() { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_Hide() { }

	private void Update() { }

	internal void 一丙丏七丅丈且与业() { }

	internal void 七丈七丁丕七丛下丏(SlotInfo 丒丞三丘且丗丕丂七) { }

	[IteratorStateMachine(typeof(丌丐东丛丁万专丅不))]
	private IEnumerable 七东业丟世丂与丐丅(float 丘丗丙上且三丒丏丛, float 专不丆业丘世万且丆) { }

	[CompilerGenerated]
	private void 丅七丌一丙丈丑世丙() { }

	internal void 万丏丆丟丄专丈丞丗(SlotInfo 上不业丏三丘与丙不) { }

	private static string 三三与丙且丘丏丙东(string 丙不业世丁丝丒丟下, CategoryNames 丌世丄上丅丐上丛丑, int 丕丁丒上上东上一丐 = 0) { }

	private void 上丏三专万丄丁丘不(bool 丘上一丟世业丅丈丗) { }

	private string 下丁上一丐丒丞丗世(int 丝三丘丂丛丙专丛丏) { }

	internal void 丌专丗丌东且丘东下(float 丘丗丙上且三丒丏丛 = 0, float 专不丆业丘世万且丆 = 0) { }

	[IteratorStateMachine(typeof(世上上世丟丐业丟丂))]
	private IEnumerator 丒丌丁丁丏丘丌且东() { }

	private void 丒丛丛下丑与与丄丕(string 丘业丑丕丕丅丙与不) { }

	private void 世丈丁上丛丐丝丏与(ItemRarity 下丐丆且丆与丝丁上, bool 丂下丗丟丞丝丄丄丙 = false) { }

	private void 世丞业丄丗丅丏不丂() { }

	internal void 世丞东丟不下东丛丁(SlotInfo 上不业丏三丘与丙不) { }

	private string 丙三专丅七丏丌丄丏(int 丝三丘丂丛丙专丛丏, out int 丙丄与丛丂丌且丏丙) { }

	internal SlotInfo 丙专丐三丞丂丞丘丟() { }

	internal void 业万丝不一东丝世万(且丁三且专丛丐丅丆 丄丞专且世丞丗丘万, bool 丘上一丟世业丅丈丗) { }

	private void 丛丈丏丄丅与丅下丒(UIScrollView 丕丙丝万丘丞丞丄丑, Vector3 丙丌丁三丈万丆一下) { }

	internal UIBasicSprite 丟三丕丟丟丝丘不万() { }

}
