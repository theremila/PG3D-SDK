//Type is in global namespace

public class WeaponReloadShieldAreaEffect : WeaponReloadEffect
{
	[CompilerGenerated]
	private sealed class 一丂三丏丝且业一世 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponReloadShieldAreaEffect <>4__this; //Field offset: 0x20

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
		public 一丂三丏丝且业一世(int <>1__state) { }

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

	[Header("Self Shield")]
	[SerializeField]
	private float selfShieldValue; //Field offset: 0x38
	[SerializeField]
	private float selfShieldDuration; //Field offset: 0x3C
	[Header("Teammate Shield")]
	[SerializeField]
	private bool shieldTeammates; //Field offset: 0x40
	[SerializeField]
	private float teammateShieldValue; //Field offset: 0x44
	[SerializeField]
	private float teammateShieldDuration; //Field offset: 0x48
	[SerializeField]
	private float teammateRadius; //Field offset: 0x4C
	[Header("Shield Settings")]
	[SerializeField]
	private int shieldPrefabID; //Field offset: 0x50
	[SerializeField]
	private 丛业丙丐与且万丒万 shieldEffectType; //Field offset: 0x54
	private Coroutine 丞丞与一丗世万专丈; //Field offset: 0x58

	public WeaponReloadShieldAreaEffect() { }

	[IteratorStateMachine(typeof(一丂三丏丝且业一世))]
	private IEnumerator 七丌三丆万一丝东丕() { }

	internal virtual void 丏万丛丄丗丄与专上() { }

}
