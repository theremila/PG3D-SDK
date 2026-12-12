//Type is in global namespace

internal class HeatGeneratorController : TurretController_MedStation
{
	[CompilerGenerated]
	private sealed class 丏丌丟丈东丘丛丌丕 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HeatGeneratorController <>4__this; //Field offset: 0x20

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
		public 丏丌丟丈东丘丛丌丕(int <>1__state) { }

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

	[Header("Heal Area")]
	[SerializeField]
	private float healPoints; //Field offset: 0x1D8
	[SerializeField]
	private float healTime; //Field offset: 0x1DC
	private float 丝且丏丘丄专七不东; //Field offset: 0x1E0
	[Header("Armor Area")]
	[SerializeField]
	private float armorPoints; //Field offset: 0x1E4
	[SerializeField]
	private float armorTime; //Field offset: 0x1E8
	private float 丒丛丅丞丂丙世一丑; //Field offset: 0x1EC
	[Header("Ammo Area")]
	[SerializeField]
	private int ammoPoints; //Field offset: 0x1F0
	[SerializeField]
	private float ammoTime; //Field offset: 0x1F4
	private float 丛丕世丐丑丁丑世万; //Field offset: 0x1F8
	[Header("Damage Area")]
	[SerializeField]
	private float damageCooldown; //Field offset: 0x1FC
	public float radius; //Field offset: 0x200
	private bool 上丙丏七丁万丘丄丏; //Field offset: 0x204
	public HeatShield heatShield; //Field offset: 0x208
	private float 丞东一丁丁丝丌与三; //Field offset: 0x210
	[CanBeNull]
	private Coroutine 专丅丈丂丌丏一丗丏; //Field offset: 0x218

	public HeatGeneratorController() { }

	private void OnDisable() { }

	public void UpdateInsideState(bool 丗丆丌与丏丄丈丑丝) { }

	protected void 万丝下丙丝丛丘万上() { }

	protected virtual void 三一丅不七丕万世丌() { }

	protected virtual void 不丅业且业不丒丏丕(string 丂丙与丄丒丄丐不世, AnimationClip 世丁专一万丐不丛丈) { }

	[IteratorStateMachine(typeof(丏丌丟丈东丘丛丌丕))]
	protected IEnumerator 丏丝与三万业上丐丑() { }

	protected virtual void 丒专丒丄丟丐丂丏丙() { }

	protected virtual void 丛丌不与专专丝专丏() { }

}
