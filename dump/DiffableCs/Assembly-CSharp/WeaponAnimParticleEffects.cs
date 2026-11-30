//Type is in global namespace

public class WeaponAnimParticleEffects : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<WeaponAnimEffectData, Boolean> <>9__17_0; //Field offset: 0x8
		public static Action<GameObject> <>9__20_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 丘丟丗丌七丞丕丘丒(WeaponAnimEffectData e) { }

		internal void 丟不丁七与一东丁七(GameObject x) { }

	}

	[CompilerGenerated]
	private sealed class 丆上与丆丞三七下七
	{
		public WeaponAnimEffectData effectData; //Field offset: 0x10
		public AnimationClip animationClip; //Field offset: 0x18

		public 丆上与丆丞三七下七() { }

		internal bool 丅丗丑丁丗丄丆丏世(AnimationEvent e) { }

		internal bool 丕丘丗丄三丙丞丐丐(AnimationEvent e) { }

	}

	[SerializeField]
	[七世与丄专丌丁七东]
	private WeaponAnimEffectData _currentEffect; //Field offset: 0x20
	[CompilerGenerated]
	private bool <丌上东丑东三与丐丝>k__BackingField; //Field offset: 0x28
	private List<GameObject> 丏丐丌丗不专万丐丝; //Field offset: 0x30
	private bool 上丛七上丟丅丌一丌; //Field offset: 0x38
	private bool 万丆丒丁丒丗丞丞丏; //Field offset: 0x39
	[SerializeField]
	[七世与丄专丌丁七东]
	private string _lastFinishedAnimationName; //Field offset: 0x40
	[SerializeField]
	[七世与丄专丌丁七东]
	private string _lastStartedAnimationName; //Field offset: 0x48
	public WeaponAnimEffectData[] effects; //Field offset: 0x50

	public bool 与下丈一丐丝丕丅丛
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	private List<GameObject> 丙下丕万七丈丗一三
	{
		private get { } //Length: 436
	}

	public WeaponAnimParticleEffects() { }

	public void ActivateDefaultEffect() { }

	public void DisableEffectForAnimation(string 丄三丕不七与丁丆丐) { }

	[CompilerGenerated]
	public bool get_DisableAllEffects() { }

	public List<GameObject> GetListAnimEffects() { }

	private void OnAnimationFinished(string animationName) { }

	private void OnEnable() { }

	private void OnStartAnimEffects(string animationName) { }

	[CompilerGenerated]
	public void set_DisableAllEffects(bool 丞丟丟上七丗不下丐) { }

	private void Start() { }

	private WeaponAnimEffectData 丂丏丕丕业丈上丒世(string 东且一一丙丐丆不世) { }

	private string 七丁七丘专丗上七丑() { }

	private void 丄专与业丅丅丌丒丈(WeaponAnimEffectData 七一七丞丞下业丈丙, bool 下丛万丄丈一丗丘丕) { }

	internal void 不丈上丄丗与与丘丗(string 丄三丕不七与丁丆丐, bool 丈丅丘丈丏且东下丑) { }

	private List<GameObject> 丒丙丑丙丑世上业与() { }

	private void 且丁业丕丝与三三东(WeaponAnimEffectData 七一七丞丞下业丈丙) { }

	private void 且三丘丙丒丛与丒丘() { }

	private bool 世丅丈丛丑丘丒丕丞(string 东且一一丙丐丆不世) { }

}
