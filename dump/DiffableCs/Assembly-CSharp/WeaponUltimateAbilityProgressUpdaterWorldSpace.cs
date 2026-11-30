//Type is in global namespace

[ExecuteInEditMode]
internal sealed class WeaponUltimateAbilityProgressUpdaterWorldSpace : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 七丄丏三万丄丈丒三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponUltimateAbilityProgressUpdaterWorldSpace <>4__this; //Field offset: 0x20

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
		public 七丄丏三万丄丈丒三(int <>1__state) { }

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
	private sealed class 丌丟丞丈丙丂一丁丈 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponUltimateAbilityProgressUpdaterWorldSpace <>4__this; //Field offset: 0x20
		private float <timer>5__2; //Field offset: 0x28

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
		public 丌丟丞丈丙丂一丁丈(int <>1__state) { }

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

	[Header("Objects settings")]
	[SerializeField]
	private bool useMassive; //Field offset: 0x50
	[SerializeField]
	private bool inverseObjectsToggle; //Field offset: 0x51
	[SerializeField]
	private GameObject[] progressObjects; //Field offset: 0x58
	[SerializeField]
	private bool isActivateOnlyCurrentObjects; //Field offset: 0x60
	[Header("Material settings")]
	[SerializeField]
	[Tooltip("Если более одного скрипта на одном объекте, то используем эту настройку только на одном!!!")]
	private bool useBar; //Field offset: 0x61
	[SerializeField]
	private Renderer bar; //Field offset: 0x68
	[SerializeField]
	private string barPropertyName; //Field offset: 0x70
	[Range(0, 1)]
	[SerializeField]
	private float editorSimulationValue; //Field offset: 0x78
	[SerializeField]
	private int editorHitCount; //Field offset: 0x7C
	[SerializeField]
	private int barMatIndex; //Field offset: 0x80
	[SerializeField]
	private bool smoothBarChange; //Field offset: 0x84
	[SerializeField]
	private float fillUpSpeed; //Field offset: 0x88
	[SerializeField]
	private float fillDownSpeed; //Field offset: 0x8C
	private int 丆丙业七丑专丛且丞; //Field offset: 0x90
	private Material 一丌万丟七七丛丑东; //Field offset: 0x98
	private bool 丈丝丏三丐七丆专且; //Field offset: 0xA0
	private float 丞丘一丒丞丑丗东丈; //Field offset: 0xA4
	private WeaponSounds 丆一丞丈东丘丙丑丙; //Field offset: 0xA8
	private bool 丅丝丛丝丌丈丈丄丅; //Field offset: 0xB0
	private WeaponUltimateAbility 丄万世丟丒丏东丐丌; //Field offset: 0xB8
	private Coroutine 丟且丕丗丁丆丑丑上; //Field offset: 0xC0

	public WeaponUltimateAbilityProgressUpdaterWorldSpace() { }

	private void Awake() { }

	private void Update() { }

	internal void 上一丐不业三三专与() { }

	internal void 丐七世不丏专丆丌三() { }

	[IteratorStateMachine(typeof(丌丟丞丈丙丂一丁丈))]
	private IEnumerator 丑丅丕三丕丞丌且丅() { }

	private void 丑专丙丕丅丐七丅丝(float 丘业丞丕丗三三且三) { }

	private void 专上业万丁丌丝与丝(float 丘业丞丕丗三三且三) { }

	[IteratorStateMachine(typeof(七丄丏三万丄丈丒三))]
	private IEnumerator 丞丌丈丟与东丆丕丏() { }

}
