//Type is in global namespace

public class BaseDefenceHPController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丄丆丄丟丈丅且丐丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BaseDefenceHPController <>4__this; //Field offset: 0x20
		public float rawValue; //Field offset: 0x28
		public float delta; //Field offset: 0x2C
		public float startProg; //Field offset: 0x30
		public float endProg; //Field offset: 0x34
		private HPSegment <seg>5__2; //Field offset: 0x38
		private float <elapsed>5__3; //Field offset: 0x40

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
		public 丄丆丄丟丈丅且丐丞(int <>1__state) { }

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
	private sealed class 不丌下丘一丘业万丈 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public int health; //Field offset: 0x20
		public 丗丂丝丛丕七丐不上 buildType; //Field offset: 0x24
		public BaseDefenceHPController <>4__this; //Field offset: 0x28
		private SimpleTweenePlayer <tweener>5__2; //Field offset: 0x30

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
		public 不丌下丘一丘业万丈(int <>1__state) { }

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
	private sealed class 丙丆不丘东丞不丒丅
	{
		public int health; //Field offset: 0x10

		public 丙丆不丘东丞不丒丅() { }

		internal void 丅丙不丞丘一丘且不(UILabel x) { }

	}

	[Header("Health Settings")]
	[Header("Animation Settings")]
	[SerializeField]
	private float _timeDelay; //Field offset: 0x20
	[SerializeField]
	private float _timeAnimation; //Field offset: 0x24
	[Header("UI Structure")]
	[SerializeField]
	private int _maxWidth; //Field offset: 0x28
	[SerializeField]
	public HPSegment[] _segments; //Field offset: 0x30
	[Header("Custom Layout")]
	[SerializeField]
	private WidgetLayout _layoutComponent; //Field offset: 0x38
	[Header("Notif Tweeners")]
	[SerializeField]
	private SimpleTweenePlayer defenceTweener; //Field offset: 0x40
	[SerializeField]
	private SimpleTweenePlayer turretTweener; //Field offset: 0x48
	[SerializeField]
	private List<UILabel> tweenerLabels; //Field offset: 0x50
	[SerializeField]
	private float _tweenerHideTimeDelay; //Field offset: 0x58
	public GameObject redMark; //Field offset: 0x60
	private Coroutine 丌丟七业丛业丐东世; //Field offset: 0x68
	private float 万丛丗下丆丟专丆丅; //Field offset: 0x70
	private float 七丝丏丙丆丂丁丕丞; //Field offset: 0x74

	public float 一丆丝万丆丄丙丝丁
	{
		 get { } //Length: 52
	}

	public bool 万世业下丑世下业东
	{
		 get { } //Length: 59
	}

	public BaseDefenceHPController() { }

	private void Awake() { }

	public void DoLayout() { }

	public bool get_IsActive() { }

	public float get_MaxHealth() { }

	public int GetTargetIndex(丗丂丝丛丕七丐不上 丑丅丒丂丘万丟上业) { }

	private void OnValidate() { }

	public void RefreshAllWidgets() { }

	public void SetImmediateProgressBarUpdate(bool 不丒世三丟三丞专丐) { }

	public void SetMaxHealth(丗丂丝丛丕七丐不上 丑丅丒丂丘万丟上业, int 七丘世丙丗丑丟东丛) { }

	public void UpdateHealth(丗丂丝丛丕七丐不上 丑丅丒丂丘万丟上业, float 下与丏世丝万世丈不) { }

	private bool 丆丆七与丐丛丌与丐() { }

	[IteratorStateMachine(typeof(不丌下丘一丘业万丈))]
	private IEnumerator 下丄万七丌一且丐丞(丗丂丝丛丕七丐不上 丑丅丒丂丘万丟上业, int 丄丞七世不一丘专丐) { }

	[IteratorStateMachine(typeof(丄丆丄丟丈丅且丐丞))]
	private IEnumerator 与丈丑丑且且一三丆(int 与下七丁丅丞万丈丗, float 丅丁丂且专丙万东七, float 丄世丞丒丝丕丝丅丒, float 丏丟七东上上且丑且, float 东且丛丕丕上丙三丐) { }

}
