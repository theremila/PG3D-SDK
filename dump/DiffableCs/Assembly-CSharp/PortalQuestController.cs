//Type is in global namespace

public class PortalQuestController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__19_0; //Field offset: 0x8
		public static Func<PortalQuestList, 丒万七丂且丆下丐丐> <>9__20_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void 丂丌三丁丞三丒东与() { }

		internal 丒万七丂且丆下丐丐 且丕一丟丒三丛丐丌(PortalQuestList list) { }

	}

	[CompilerGenerated]
	private sealed class 丏七丑丅专丒丛丛东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PortalQuestController <>4__this; //Field offset: 0x20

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
		public 丏七丑丅专丒丛丛东(int <>1__state) { }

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
	private sealed class 业丟丐世万丌一下丑
	{
		public Random random; //Field offset: 0x10

		public 业丟丐世万丌一下丑() { }

		internal int 丏丙丈且丛且一丙丌(PortalQuestList _) { }

	}

	[CompilerGenerated]
	private sealed class 东上丙丞三丅丆七丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameObject overlay; //Field offset: 0x20
		public PortalQuestController <>4__this; //Field offset: 0x28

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
		public 东上丙丞三丅丆七丑(int <>1__state) { }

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

	private const float 丈丐七丙丏丑丝上丝; //Field offset: 0x0
	private const int 丝丁丕丞万丙丆丝东; //Field offset: 0x0
	private const string 七且丌丗丌丑丙丝丛; //Field offset: 0x0
	public static bool HasMistake; //Field offset: 0x0
	[SerializeField]
	private string _correctOverlayPath; //Field offset: 0x20
	[SerializeField]
	private string _wrongOverlayPath; //Field offset: 0x28
	[SerializeField]
	private List<PortalQuestList> _portalQuestLists; //Field offset: 0x30
	[SerializeField]
	private List<QuestDecalHolders> _decalHolders; //Field offset: 0x38
	[SerializeField]
	private bool _randomizePortals; //Field offset: 0x40
	[SerializeField]
	private bool _showArrowAfterFinalPortal; //Field offset: 0x41
	private List<PortalQuestList> 丌万且丆丕东业三丈; //Field offset: 0x48
	private PortalQuestList 专丈万东丈专专专丙; //Field offset: 0x50
	private GameObject 丒丘丙与上与与丞丄; //Field offset: 0x58
	private GameObject 丞丟专丈且一万丞业; //Field offset: 0x60
	private Coroutine 丅七丗专丛三业丘丕; //Field offset: 0x68
	private int 丈丌七丈丏丐三丑丗; //Field offset: 0x70

	public PortalQuestController() { }

	private void Awake() { }

	public void EnterTrigger(PortalQuestList 丈丙丑丅一丂丒丈七) { }

	public void EnterWrongTrigger() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(丏七丑丅专丒丛丛东))]
	private IEnumerator 丌丑下丞专一丑业丝() { }

	private void 丏业丕下上三七世丄(GameObject 与丈世下三专三丈三) { }

	[IteratorStateMachine(typeof(东上丙丞三丅丆七丑))]
	private IEnumerator 丒专丗丞与丐且丙丒(GameObject 与丈世下三专三丈三) { }

	private void 丛万丁与丒三世万丗() { }

}
