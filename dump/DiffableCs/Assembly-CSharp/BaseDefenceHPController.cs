//Type is in global namespace

public class BaseDefenceHPController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丄丝丏东专丆与下丙 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public int health; //Field offset: 0x20
		public 上下丘业且丙丛丟丂 buildType; //Field offset: 0x24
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
		public 丄丝丏东专丆与下丙(int <>1__state) { }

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
	private sealed class 丑丗万七丆丞一不丘 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丑丗万七丆丞一不丘(int <>1__state) { }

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
	private sealed class 业丆丝三世与丛与丁
	{
		public int health; //Field offset: 0x10

		public 业丆丝三世与丛与丁() { }

		internal void 且丁丁世丏丏丛丌东(UILabel x) { }

	}

	[Header("Animation Settings")]
	[Header("Health Settings")]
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
	private Coroutine 业丅万万丑丌丈丐丏; //Field offset: 0x68
	private float 丘丏丄世丞七丄东丙; //Field offset: 0x70
	private float 丂一丝丆丏且且丏不; //Field offset: 0x74

	public bool 丁不七且丞世一三与
	{
		 get { } //Length: 59
	}

	public float 丞与三与专专丟丂丑
	{
		 get { } //Length: 52
	}

	public BaseDefenceHPController() { }

	private void Awake() { }

	public void DoLayout() { }

	public bool get_IsActive() { }

	public float get_MaxHealth() { }

	public int GetTargetIndex(上下丘业且丙丛丟丂 世万丞丌东丑丄丂丏) { }

	private void OnValidate() { }

	public void RefreshAllWidgets() { }

	public void SetImmediateProgressBarUpdate(bool 丟三丘且丅专东丒丙) { }

	public void SetMaxHealth(上下丘业且丙丛丟丂 世万丞丌东丑丄丂丏, int 丟丂丞业业下丅东不) { }

	public void UpdateHealth(上下丘业且丙丛丟丂 世万丞丌东丑丄丂丏, float 上丟丛一丄丟万丁丌) { }

	[IteratorStateMachine(typeof(丄丝丏东专丆与下丙))]
	private IEnumerator 一丛丝世丄丟东丘丟(上下丘业且丙丛丟丂 世万丞丌东丑丄丂丏, int 万丏丌业东丈丏丅丗) { }

	private bool 上丟七丛丅丗与业丞() { }

	[IteratorStateMachine(typeof(丑丗万七丆丞一不丘))]
	private IEnumerator 世东丑丁世丆丑一丂(int 丏下与丆七丄丛丂丏, float 丒一丁丁不丘丛丗万, float 业丌一丂专不丑丑与, float 一丏上丌丈丈丘万丁, float 世丝丟丈丑专丐丘丞) { }

}
