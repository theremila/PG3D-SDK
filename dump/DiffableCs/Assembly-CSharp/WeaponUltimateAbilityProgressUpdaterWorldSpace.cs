//Type is in global namespace

[ExecuteInEditMode]
internal sealed class WeaponUltimateAbilityProgressUpdaterWorldSpace : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丆丑丆丑业万丏丌三 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丆丑丆丑业万丏丌三(int <>1__state) { }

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
	private sealed class 与丘上上丑不丂世丅 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 与丘上上丑不丂世丅(int <>1__state) { }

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
	private int 丒且上丂不专与丒丏; //Field offset: 0x90
	private Material 一丒丄丝丂丅丌上丆; //Field offset: 0x98
	private bool 丁且且丂丆丏丐丛下; //Field offset: 0xA0
	private float 丕万丂且七丑下丑业; //Field offset: 0xA4
	private WeaponSounds 丑一万丐且三万一下; //Field offset: 0xA8
	private bool 世丆一丗丈丅丑不与; //Field offset: 0xB0
	private WeaponUltimateAbility 丑且专下上下丄七丞; //Field offset: 0xB8
	private Coroutine 丂丏世丐丏丒业丒丞; //Field offset: 0xC0

	public WeaponUltimateAbilityProgressUpdaterWorldSpace() { }

	private void Awake() { }

	private void Update() { }

	internal void 丁丙且丙世丙且与上() { }

	[IteratorStateMachine(typeof(丆丑丆丑业万丏丌三))]
	private IEnumerator 上丄丈东丄下丒专一() { }

	private void 上丄三七丛丘丐丄丌(float 丏上丑不丘且下一丟) { }

	private void 下与丞下丗丂丙丏丌(float 丏上丑不丘且下一丟) { }

	internal void 丐上万下业丂三丟丈() { }

	[IteratorStateMachine(typeof(与丘上上丑不丂世丅))]
	private IEnumerator 丟业七且丅丞丈丈丛() { }

}
