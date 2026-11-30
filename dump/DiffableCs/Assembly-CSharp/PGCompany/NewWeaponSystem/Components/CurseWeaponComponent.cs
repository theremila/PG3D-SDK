namespace PGCompany.NewWeaponSystem.Components;

[DisallowMultipleComponent]
public sealed class CurseWeaponComponent : WeaponComponent
{
	[CompilerGenerated]
	private sealed class 丟专上丙丘业下丕丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CurseWeaponComponent <>4__this; //Field offset: 0x20
		private float <normalizedTime>5__2; //Field offset: 0x28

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
		public 丟专上丙丘业下丕丟(int <>1__state) { }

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

	[Header("Curse")]
	[SerializeField]
	[Tooltip("How long the curse mark stays on the victim, in seconds.")]
	private float curseTime; //Field offset: 0x58
	[SerializeField]
	[Tooltip("Damage multiplier applied to every subsequent hit on the cursed target while the mark is active.")]
	private float curseDamageMultiplier; //Field offset: 0x5C
	[SerializeField]
	[Tooltip("Index of the visual mark inside PlayerDamageable.cursedMark[] / BaseBot.curseIcon[] / DevDummyController.curseIcon[].")]
	private int curseMarkId; //Field offset: 0x60
	[CompilerGenerated]
	private 东与一丈丄丅丒丟丁 <丌与丑七丂丈丌世丅>k__BackingField; //Field offset: 0x68
	private Coroutine 东丙三业丐七丈丝丂; //Field offset: 0x70

	public float 丂东丝丕丙万一专万
	{
		 get { } //Length: 6
	}

	public int 下丗万业不东世三丑
	{
		 get { } //Length: 4
	}

	public float 丙丞丑下不丏且不丄
	{
		 get { } //Length: 6
	}

	internal 东与一丈丄丅丒丟丁 丛与与丞丅与丛丗世
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CurseWeaponComponent() { }

	public float get_CurseDamageMultiplier() { }

	public int get_CurseMarkId() { }

	public float get_CurseTime() { }

	[CompilerGenerated]
	internal 东与一丈丄丅丒丟丁 丁丈丐丙丗丘专东且() { }

	private void 万一丒下丘与东丞丟(东与一丈丄丅丒丟丁 下丑丞丛丛丏世丐丆, bool 丈丅丘丈丏且东下丑) { }

	[IteratorStateMachine(typeof(丟专上丙丘业下丕丟))]
	private IEnumerator 万丞三上丈丂不丝一() { }

	[CompilerGenerated]
	private void 世丒东丌丅丝业丄丆(东与一丈丄丅丒丟丁 丞丟丟上七丗不下丐) { }

	internal float 丙下丟世不一丝专丐(东与一丈丄丅丒丟丁 一丙丈丅丑一世丛丑) { }

	internal void 丛东且世丐与丒丌上() { }

	internal void 丟且专丗丏丝丄丈丞(东与一丈丄丅丒丟丁 下丑丞丛丛丏世丐丆) { }

}
