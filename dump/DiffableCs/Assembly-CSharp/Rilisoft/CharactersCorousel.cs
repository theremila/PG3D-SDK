namespace Rilisoft;

public class CharactersCorousel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丙东丝丝丄世丄丆丐 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丙东丝丝丄世丄丆丐(int <>1__state) { }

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
	private float 丂不七丗下且不丒丕; //Field offset: 0x24
	private float 东丙丏丐不丙丐万丛; //Field offset: 0x28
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
	private Nullable<Quaternion> 丟丑下不下三丁丗不; //Field offset: 0x5C
	[SerializeField]
	private float _dragSpeed; //Field offset: 0x70
	private bool 丄丟丌丘丛丛一丗世; //Field offset: 0x74
	private int 万且丄丄世万丒丈丐; //Field offset: 0x78
	[SerializeField]
	private float _radius; //Field offset: 0x7C
	[SerializeField]
	private float _rotateSpeed; //Field offset: 0x80
	private int 丗七丈丂且业专且且; //Field offset: 0x84
	[CompilerGenerated]
	private int <丑不丟丁丂丗丟丟丄>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private Action<Int32> 与专丛世丟七世丂丑; //Field offset: 0x90

	public event Action<Int32> 与专丛世丟七世丂丑
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public bool 一丐三万丛业丕丞丙
	{
		 get { } //Length: 44
		 set { } //Length: 114
	}

	public CharactersCorouselItem 七且丞丕三丘丟专丏
	{
		 get { } //Length: 90
	}

	public private int 业丞且丐丕与业丈丘
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public CharactersCorousel() { }

	[CompilerGenerated]
	public void add_OnDragStopped(Action<Int32> 丞丟丟上七丗不下丐) { }

	public CharactersCorouselItem get_SelectedItem() { }

	[CompilerGenerated]
	public int get_SettedCharactersCount() { }

	public bool get_Visible() { }

	public CharactersCorouselItem GetItem(int 丛丕丌丟丕丙丅丂丟) { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnDragStopped(Action<Int32> 丞丟丟上七丗不下丐) { }

	public void RotateTo(int 专上丛丑丂东丆丙丕) { }

	public void set_Visible(bool 丞丟丟上七丗不下丐) { }

	public void Setup(int 三不丗丕丝万世丕丈, Camera 丂与世与丛丁丂三不 = null) { }

	private void Update() { }

	private Vector3 丄丝丟与下丐丏东一(Vector3 丝七丂丝七丈且丁下, float 丛丛丙丑丄丛丅丌不, int 三不丗丕丝万世丕丈, int 专上丛丑丂东丆丙丕) { }

	private void 丅丕丙丞丄丌东丛东() { }

	[IteratorStateMachine(typeof(丙东丝丝丄世丄丆丐))]
	private IEnumerator 万七丑丌下丞丒丏下() { }

	private void 丈丁丂丐万丙丐丙丟(Vector2 丏丟七东上上且丑且) { }

	[CompilerGenerated]
	private void 丈丏七丙七业丝丙且(int 丞丟丟上七丗不下丐) { }

	private void 丏万丐丕丏丗三丝上() { }

	private void 且丈丏与世一丈丞且() { }

	private int 世丅丆丅三世专不七() { }

	private void 丘丆业不东丟丕世丞(int 专丗上丕丅丅东丝上) { }

	private float 丛丁一丞东丟丕三丑(int 三不丗丕丝万世丕丈, int 专上丛丑丂东丆丙丕) { }

}
