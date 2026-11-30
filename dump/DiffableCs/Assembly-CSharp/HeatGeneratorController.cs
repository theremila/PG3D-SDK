//Type is in global namespace

internal class HeatGeneratorController : TurretController_MedStation
{
	[CompilerGenerated]
	private sealed class 丕下业专丄万丟丈业 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丕下业专丄万丟丈业(int <>1__state) { }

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
	private float 丆专丅且丂一丗东丆; //Field offset: 0x1E0
	[Header("Armor Area")]
	[SerializeField]
	private float armorPoints; //Field offset: 0x1E4
	[SerializeField]
	private float armorTime; //Field offset: 0x1E8
	private float 三三丑丟与丗丝万丞; //Field offset: 0x1EC
	[Header("Ammo Area")]
	[SerializeField]
	private int ammoPoints; //Field offset: 0x1F0
	[SerializeField]
	private float ammoTime; //Field offset: 0x1F4
	private float 业丟三丛丗丕下三丁; //Field offset: 0x1F8
	[Header("Damage Area")]
	[SerializeField]
	private float damageCooldown; //Field offset: 0x1FC
	public float radius; //Field offset: 0x200
	private bool 丅丅丟丑业丄丞丈不; //Field offset: 0x204
	public HeatShield heatShield; //Field offset: 0x208
	private float 不丆丘世七丝三丑世; //Field offset: 0x210
	[CanBeNull]
	private Coroutine 丑与丂丄不丐丒丌一; //Field offset: 0x218

	public HeatGeneratorController() { }

	private void OnDisable() { }

	public void UpdateInsideState(bool 上世丘世上丕一丆与) { }

	[IteratorStateMachine(typeof(丕下业专丄万丟丈业))]
	protected IEnumerator 丄丏丝下专丐丌业丁() { }

	protected virtual void 三业丈丝丑与上七丕() { }

	protected void 三丝不丛下一丈丟丕() { }

	protected virtual void 上丛丅丞丆丝不丆丟() { }

	protected virtual void 丌丙丗丐丆一东丂且() { }

	protected virtual void 世丕丂丑万丝一丒丏(string 丞丐丄丅万丏不丟丆, AnimationClip 丞丌专丝万丟丄丁丂) { }

}
