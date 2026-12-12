//Type is in global namespace

internal class WeaponReloadHologramProjector : WeaponReloadEffect
{
	[CompilerGenerated]
	private sealed class 丄丟业丌丟丒一丂丞 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public WeaponReloadHologramProjector <>4__this; //Field offset: 0x28
		private 下丌丒三丗万万丈丅 <>8__1; //Field offset: 0x30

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
		public 丄丟业丌丟丒一丂丞(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 下丌丒三丗万万丈丅
	{
		public TurretController_HologramProjector hologram; //Field offset: 0x10

		public 下丌丒三丗万万丈丅() { }

		internal bool 且丙世丅七专丏丗一() { }

	}

	[Header("Hologram settings")]
	[SerializeField]
	private string hologramPrefabName; //Field offset: 0x38
	[SerializeField]
	private float hologramTime; //Field offset: 0x40
	[SerializeField]
	private float hologramHeal; //Field offset: 0x44

	public WeaponReloadHologramProjector() { }

	internal virtual void 一丞三丞丘丅丆丐丂() { }

	[IteratorStateMachine(typeof(丄丟业丌丟丒一丂丞))]
	private IEnumerable 丕一丘与三一三丙不() { }

}
