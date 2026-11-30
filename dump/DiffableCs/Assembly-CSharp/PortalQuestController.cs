//Type is in global namespace

public class PortalQuestController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__19_0; //Field offset: 0x8
		public static Func<PortalQuestList, 不丟丛一丕丌世丘丒> <>9__20_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal 不丟丛一丕丌世丘丒 丄丟上不丈三丑丞业(PortalQuestList list) { }

		internal void 丅丈万丆丏丅丆一丕() { }

	}

	[CompilerGenerated]
	private sealed class 专一丈下东上丛丏丘
	{
		public Random random; //Field offset: 0x10

		public 专一丈下东上丛丏丘() { }

		internal int 七世丑万三丗下一与(PortalQuestList _) { }

	}

	[CompilerGenerated]
	private sealed class 丝业三丅丌丕与一一 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丝业三丅丌丕与一一(int <>1__state) { }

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
	private sealed class 丞丆与丐丄丅不丌与 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丞丆与丐丄丅不丌与(int <>1__state) { }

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

	private const float 丗丞丛一丂万丘与丁; //Field offset: 0x0
	private const int 下世业丂不丞丂丁丏; //Field offset: 0x0
	private const string 丘东丒丟一万丘丌丈; //Field offset: 0x0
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
	private List<PortalQuestList> 丐丞上丈业丈丝且上; //Field offset: 0x48
	private PortalQuestList 万丑东丆且不丅丈下; //Field offset: 0x50
	private GameObject 上三业三业丐七世丏; //Field offset: 0x58
	private GameObject 丈业丙七上丗丌丕丌; //Field offset: 0x60
	private Coroutine 丝丄丘丑丆丝一丛七; //Field offset: 0x68
	private int 丙丘丄丐东丕一丟一; //Field offset: 0x70

	public PortalQuestController() { }

	private void Awake() { }

	public void EnterTrigger(PortalQuestList 丗丌丙丄丂世七丄世) { }

	public void EnterWrongTrigger() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(丞丆与丐丄丅不丌与))]
	private IEnumerator 丂丆丈上丁七与丞业(GameObject 丙丆丑丒世丄丄丞专) { }

	private void 下世万丂丝丈丒且丘(GameObject 丙丆丑丒世丄丄丞专) { }

	[IteratorStateMachine(typeof(丝业三丅丌丕与一一))]
	private IEnumerator 不丞丌三不下丁丏七() { }

	private void 丑丄万东丗丏丐丆丄() { }

}
