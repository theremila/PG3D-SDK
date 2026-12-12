namespace PGCompany.NewWeaponSystem.Components;

[DisallowMultipleComponent]
public sealed class CurseWeaponComponent : WeaponComponent
{
	[CompilerGenerated]
	private sealed class 丅丄上下丆且丛丗丌 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丅丄上下丆且丛丗丌(int <>1__state) { }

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
	private 世一世丝三丅丗东丏 <七丏丞丁丝丐丟东丛>k__BackingField; //Field offset: 0x68
	private Coroutine 丁丙丗业丈世上丑丑; //Field offset: 0x70

	public float 丁丝丄丞与上丈丆丟
	{
		 get { } //Length: 6
	}

	internal 世一世丝三丅丗东丏 专丕丄丒丒丄丟丙七
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public int 且丄丂下丁丄丁与业
	{
		 get { } //Length: 4
	}

	public float 丞上一丁丑世且三一
	{
		 get { } //Length: 6
	}

	public CurseWeaponComponent() { }

	public float get_CurseDamageMultiplier() { }

	public int get_CurseMarkId() { }

	public float get_CurseTime() { }

	[CompilerGenerated]
	internal 世一世丝三丅丗东丏 丂丛丛丙丞丘丒丆丁() { }

	internal void 丅丄且业丝丙七且专() { }

	[CompilerGenerated]
	private void 丅东丙丐丏丛与丄丏(世一世丝三丅丗东丏 丞丟丙丅下万丒丙七) { }

	private void 丌丗丐世丐丅三丕丌(世一世丝三丅丗东丏 上世业且丁丝且丆丘, bool 丂东丛丂上业一丘丛) { }

	internal void 丘丒丈丐下且丞丈丞(世一世丝三丅丗东丏 上世业且丁丝且丆丘) { }

	[IteratorStateMachine(typeof(丅丄上下丆且丛丗丌))]
	private IEnumerator 丛丕丐丒与丅丅上丁() { }

	internal float 东一丛丆与丛丂丏不(世一世丝三丅丗东丏 丈丟丝丙上丒丙丅丏) { }

}
