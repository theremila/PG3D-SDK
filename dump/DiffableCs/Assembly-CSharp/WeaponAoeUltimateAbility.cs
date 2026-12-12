//Type is in global namespace

internal class WeaponAoeUltimateAbility : WeaponUltimateAbility
{
	[CompilerGenerated]
	private sealed class 丅丑丄丙一与业上丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponAoeUltimateAbility <>4__this; //Field offset: 0x20
		public WeaponSounds weapon; //Field offset: 0x28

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
		public 丅丑丄丙一与业上丘(int <>1__state) { }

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

	[SerializeField]
	internal float startDelay; //Field offset: 0xB0
	[SerializeField]
	internal bool useAOEAbility; //Field offset: 0xB4
	[SerializeField]
	internal string onGroundEffectName; //Field offset: 0xB8
	[SerializeField]
	internal float damageRadius; //Field offset: 0xC0
	[SerializeField]
	internal 下业丏丗丅丁丞丁丂 typeDead; //Field offset: 0xC4
	[SerializeField]
	internal bool isPoison; //Field offset: 0xC8
	[SerializeField]
	internal WeaponInfoForPoison poisonSettings; //Field offset: 0xD0
	[SerializeField]
	internal bool isEnemyGroundEffectOnUltimate; //Field offset: 0xD8
	[Header("ElectricShock")]
	public bool isElectricShock; //Field offset: 0xD9
	[Range(0, 1)]
	public float electricShockCoeff; //Field offset: 0xDC
	public float electricShockTime; //Field offset: 0xE0
	private Coroutine 丞丘丗专丞丄专丑丝; //Field offset: 0xE8

	public WeaponAoeUltimateAbility() { }

	private void OnDestroy() { }

	internal virtual void 专丌丑丞丑丒东且上(WeaponSounds 丙一下丒丗万一三丐) { }

	[IteratorStateMachine(typeof(丅丑丄丙一与业上丘))]
	private IEnumerator 丙丒上一丆业丟丞不(WeaponSounds 丙一下丒丗万一三丐) { }

}
