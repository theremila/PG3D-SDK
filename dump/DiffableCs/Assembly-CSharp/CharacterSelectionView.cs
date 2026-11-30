//Type is in global namespace

public class CharacterSelectionView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UITexture> <>9__53_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丕一丘与东不丂丅丛(UITexture x) { }

	}

	[CompilerGenerated]
	private sealed class 不丅丁丒丁丘不下与
	{
		public 丐丌丌丄不丄丏且丌 data; //Field offset: 0x10

		public 不丅丁丒丁丘不下与() { }

		internal void 与下世专丌丝万丗丒(UITexture x) { }

	}

	[CompilerGenerated]
	private sealed class 专不丏丞丘上世一三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CharacterSelectionView <>4__this; //Field offset: 0x20
		private Task<String> <task>5__2; //Field offset: 0x28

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
		public 专不丏丞丘上世一三(int <>1__state) { }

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

	private static Color 丆一上丝业不业不东; //Field offset: 0x0
	private static Color 七丌一下丏丄丗丅七; //Field offset: 0x10
	private static Color 丂丗丕世一丘丅丄世; //Field offset: 0x20
	[SerializeField]
	private CharacterInterfaceV2 _character; //Field offset: 0x20
	[SerializeField]
	private UILabel[] _levelLabel; //Field offset: 0x28
	[SerializeField]
	private UILabel[] _nameLabel; //Field offset: 0x30
	[SerializeField]
	private UILabel[] _clanNameLabel; //Field offset: 0x38
	[SerializeField]
	private UITexture[] _clanTexture; //Field offset: 0x40
	[SerializeField]
	private UILabel[] _coinsLabel; //Field offset: 0x48
	[SerializeField]
	private UILabel[] _gemsLabel; //Field offset: 0x50
	[SerializeField]
	private UILabel _needLevelLabel; //Field offset: 0x58
	[SerializeField]
	private UILabel[] _createCharacterPriceLabel; //Field offset: 0x60
	[SerializeField]
	private UILabel[] _createCharacterRealPriceLabel; //Field offset: 0x68
	[SerializeField]
	private UILabel[] _buyStateLabel; //Field offset: 0x70
	[SerializeField]
	[Space(10)]
	private GameObject _selectedState; //Field offset: 0x78
	[SerializeField]
	private GameObject _loadingState; //Field offset: 0x80
	[SerializeField]
	private GameObject _loadedState; //Field offset: 0x88
	[SerializeField]
	private GameObject _emptyState; //Field offset: 0x90
	[SerializeField]
	private GameObject _lockedState; //Field offset: 0x98
	[SerializeField]
	private GameObject _unlockedState; //Field offset: 0xA0
	[SerializeField]
	[Space(10)]
	private List<GameObject> _currencyPriceButton; //Field offset: 0xA8
	[SerializeField]
	private GameObject[] _realPriceButton; //Field offset: 0xB0
	[SerializeField]
	private GameObject[] _currencyPriceDisabledButton; //Field offset: 0xB8
	[SerializeField]
	private GameObject[] _realPriceDisabledButton; //Field offset: 0xC0
	private string 下万丂丟丐丝丘丈三; //Field offset: 0xC8
	private string 丙万丌丌且丌与三丂; //Field offset: 0xD0
	private Texture2D 丞丂丏世世丅丕丄丘; //Field offset: 0xD8
	private string 丑丅与一丐丆万丒与; //Field offset: 0xE0
	private string 丌丕与专世丛与丂丞; //Field offset: 0xE8
	private Color 丑丈丟丘与与三东专; //Field offset: 0xF0
	private bool 丒丞丆丝东专丟业丌; //Field offset: 0x100
	private Coroutine 丒丅丗丕丑不与万丗; //Field offset: 0x108
	private SelectableButton 七丑丕丙七丙万丘丝; //Field offset: 0x110
	[CompilerGenerated]
	private int <丟丕丝丘丈下丆丞上>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private Transform <丛丟万下丏丘一丞专>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private GameObject <世下丈不且丝丆丒丐>k__BackingField; //Field offset: 0x128

	internal string 一丂上丂丅丟丌世万
	{
		internal get { } //Length: 8
	}

	internal string 丅东丟万丛丕一丄与
	{
		internal get { } //Length: 8
	}

	internal GameObject 与丞丛丙上业丒丆丞
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	internal Transform 专丆丈丟丆丞下丒且
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	internal int 丗丁丁一丆丈丈丛与
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	internal SelectableButton 业东且专丈丘丒丐专
	{
		internal get { } //Length: 153
	}

	private static CharacterSelectionView() { }

	public CharacterSelectionView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_CreateCharacter() { }

	public void U_RemoveCharacter() { }

	public void U_Select() { }

	public void U_Unlock() { }

	internal void 丂丕丁丛丁与丞专且(三丌丒丐与丏七丛丄 丗丈丕丈万丌丒丏三, Dictionary<String, Object> 丏三丄丂丐一丂丐丝) { }

	[CompilerGenerated]
	internal void 丄上世丐丒丄且丒丘(GameObject 丞丟丟上七丗不下丐) { }

	internal void 丆丏三丌与业一下万() { }

	[CompilerGenerated]
	internal GameObject 丆丏丛世丗丕丟丄东() { }

	[CompilerGenerated]
	internal int 三下万丙丙丄丄丅且() { }

	internal string 三专丟丝丝上丞丂丏() { }

	private void 丌丒业丟丝万世丌上() { }

	internal SelectableButton 不丁丈专丑东三三丑() { }

	[CompilerGenerated]
	internal Transform 与丕且万下丘丏丈丞() { }

	internal void 丏丏丏万业丗丝丒丒() { }

	[CompilerGenerated]
	internal void 丏专丗专丞丁丏三丒(Transform 丞丟丟上七丗不下丐) { }

	[IteratorStateMachine(typeof(专不丏丞丘上世一三))]
	private IEnumerator 丑丞丕且东上丌丒丛() { }

	internal void 丗丈三下世东丏下丆() { }

	internal string 丗三业丐一丝下下与() { }

	private void 且丄丕一丅上与丟丄() { }

	internal void 世丂一丑丅与下丁且() { }

	internal void 业丘丛不与丝丆丂一(七丈丂专丐丒丄专东 丁专丆且丐丛丄下丗, int 东丄东丆丙丑丄上业, bool 丘丗丕丒与丐一丙丁) { }

	private void 丛不且丕丈且万丄不() { }

	internal void 丛且不丒丒丆业与上() { }

	private string 丛丟丘丗丙丒一丒三(int 东丄东丆丙丑丄上业) { }

	[CompilerGenerated]
	internal void 丞万丅且与业专丁丈(int 丞丟丟上七丗不下丐) { }

	private void 丟下丁丞一与七丐且() { }

	internal void 丟丘上丝丟与丘丏丂(七丈丂专丐丒丄专东 丁专丆且丐丛丄下丗, int 东丄东丆丙丑丄上业, int 丕丟下丞丈丆与丛丛) { }

}
