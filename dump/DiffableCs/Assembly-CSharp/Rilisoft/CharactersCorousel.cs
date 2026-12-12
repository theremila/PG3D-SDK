namespace Rilisoft;

public class CharactersCorousel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丏上丁一丆业丟丝且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CharactersCorousel <>4__this; //Field offset: 0x20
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
		public 丏上丁一丆业丟丝且(int <>1__state) { }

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

	[SerializeField]
	private float _autoRotateAfterSecs; //Field offset: 0x20
	private float 丒一七丁丙东且丅丘; //Field offset: 0x24
	private float 七三丘丛丝丑上丏丙; //Field offset: 0x28
	[SerializeField]
	private float _autoRotateSpeed; //Field offset: 0x2C
	[SerializeField]
	private Camera charactersCamera; //Field offset: 0x30
	[SerializeField]
	private Transform _objectForRotatePers; //Field offset: 0x38
	[SerializeField]
	private Transform _centerPoint; //Field offset: 0x40
	[SerializeField]
	private UIDragInterceptor _characterDragInterceptor; //Field offset: 0x48
	[SerializeField]
	private GameObject _characterPointPrototype; //Field offset: 0x50
	[SerializeField]
	private float _characterRotateSpeed; //Field offset: 0x58
	private Nullable<Quaternion> 丁丟世丕业一丒不丌; //Field offset: 0x5C
	[SerializeField]
	private float _dragSpeed; //Field offset: 0x70
	private bool 专丒三且与丄丛丈与; //Field offset: 0x74
	private int 上东丟专丐且丒丙下; //Field offset: 0x78
	[SerializeField]
	private float _radius; //Field offset: 0x7C
	[SerializeField]
	private float _rotateSpeed; //Field offset: 0x80
	private int 丂丐丐丅丄丒下丒丅; //Field offset: 0x84
	[CompilerGenerated]
	private int <丄万丛丌丞丑七丕世>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private Action<Int32> 丛下丑业丟丗丐七一; //Field offset: 0x90

	public event Action<Int32> 丛下丑业丟丗丐七一
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public bool 万丘七丂下丁丒丁丒
	{
		 get { } //Length: 44
		 set { } //Length: 114
	}

	public private int 丑万丑万与丘丒丞丄
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public CharactersCorouselItem 丕万丌丌丏丞丕丞丌
	{
		 get { } //Length: 90
	}

	public CharactersCorousel() { }

	[CompilerGenerated]
	public void add_OnDragStopped(Action<Int32> 丞丟丙丅下万丒丙七) { }

	public CharactersCorouselItem get_SelectedItem() { }

	[CompilerGenerated]
	public int get_SettedCharactersCount() { }

	public bool get_Visible() { }

	public CharactersCorouselItem GetItem(int 专上世丏丏丛丒专丌) { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnDragStopped(Action<Int32> 丞丟丙丅下万丒丙七) { }

	public void RotateTo(int 七丙万东上丆下丅不) { }

	public void set_Visible(bool 丞丟丙丅下万丒丙七) { }

	public void Setup(int 丗丈且丌丛东丏丒专, Camera 专丅丌专三且专世下 = null) { }

	private void Update() { }

	private int 一丘丅专丙丟下专丞() { }

	private void 七丟丗业丂丞丆丕丄() { }

	private void 三丘丄丅丏上丙丆丙(int 丝丟丟业专丏丂万丗) { }

	private void 上一七丄丙一专业下() { }

	private Vector3 与与与东丏丝丗专三(Vector3 丂三万丞上世世丒丞, float 丈三丐下万丐不七丛, int 丗丈且丌丛东丏丒专, int 七丙万东上丆下丅不) { }

	private float 丏丅丄丑丈下专一丄(int 丗丈且丌丛东丏丒专, int 七丙万东上丆下丅不) { }

	private void 世丁丈丌丂丌丅丏上() { }

	private void 丘下丁专丆三丏丕丈(Vector2 一丏上丌丈丈丘万丁) { }

	[IteratorStateMachine(typeof(丏上丁一丆业丟丝且))]
	private IEnumerator 丘丘丙与丗万三丅业() { }

	[CompilerGenerated]
	private void 丟不七丆丌三丙丝万(int 丞丟丙丅下万丒丙七) { }

}
