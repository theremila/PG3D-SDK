//Type is in global namespace

public class WeaponReloadShieldAreaEffect : WeaponReloadEffect
{
	[CompilerGenerated]
	private sealed class 丟上且丘下丞专世丆 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丟上且丘下丞专世丆(int <>1__state) { }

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
	private 丝世丐丑丈丌业丗丐 shieldEffectType; //Field offset: 0x54
	private Coroutine 丈东业世丁丅丅丅丙; //Field offset: 0x58

	public WeaponReloadShieldAreaEffect() { }

	internal virtual void 一丞三丞丘丅丆丐丂() { }

	[IteratorStateMachine(typeof(丟上且丘下丞专世丆))]
	private IEnumerator 丟且丕业与丁丕七丅() { }

}
