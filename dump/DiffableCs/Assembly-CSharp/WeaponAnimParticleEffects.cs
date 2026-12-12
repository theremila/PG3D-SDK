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

		internal void 一丄丙不万丕丅专丆(GameObject x) { }

		internal bool 丗丆丏世丛丒丙丄万(WeaponAnimEffectData e) { }

	}

	[CompilerGenerated]
	private sealed class 七丌不丑与东丕与丄
	{
		public WeaponAnimEffectData effectData; //Field offset: 0x10
		public AnimationClip animationClip; //Field offset: 0x18

		public 七丌不丑与东丕与丄() { }

		internal bool 与与丈丛丐丙丛与下(AnimationEvent e) { }

		internal bool 丒丈万不世丒丆丞丛(AnimationEvent e) { }

	}

	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private WeaponAnimEffectData _currentEffect; //Field offset: 0x20
	[CompilerGenerated]
	private bool <丕不丙世丅丆丆丆丒>k__BackingField; //Field offset: 0x28
	private List<GameObject> 丂丕丄丞专丌丌三东; //Field offset: 0x30
	private bool 丐与丞丟万丈下下三; //Field offset: 0x38
	private bool 丕丌丒丁专丁丕一丕; //Field offset: 0x39
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private string _lastFinishedAnimationName; //Field offset: 0x40
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private string _lastStartedAnimationName; //Field offset: 0x48
	public WeaponAnimEffectData[] effects; //Field offset: 0x50

	public bool 丑丈丗丆丌丐丈业丁
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	private List<GameObject> 专丂三三丅丝一一丂
	{
		private get { } //Length: 436
	}

	public WeaponAnimParticleEffects() { }

	public void ActivateDefaultEffect() { }

	public void DisableEffectForAnimation(string 丙东丛丅丙世且丄七) { }

	[CompilerGenerated]
	public bool get_DisableAllEffects() { }

	public List<GameObject> GetListAnimEffects() { }

	private void OnAnimationFinished(string animationName) { }

	private void OnEnable() { }

	private void OnStartAnimEffects(string animationName) { }

	[CompilerGenerated]
	public void set_DisableAllEffects(bool 丞丟丙丅下万丒丙七) { }

	private void Start() { }

	private WeaponAnimEffectData 丄丆丂丝下上丁七专(string 丕七东丅丁丙丐丛丗) { }

	private void 丅丝丘丛丌世世七丟(WeaponAnimEffectData 东丄丙万丈上丄上丁) { }

	private List<GameObject> 丆丕且万七丟万东丄() { }

	internal void 上万下且且世丑与丐(string 丙东丛丅丙世且丄七, bool 丂东丛丂上业一丘丛) { }

	private string 丐丝丐丙丅丈丂且丂() { }

	private void 丑下丈丕丛七不丈丐(WeaponAnimEffectData 东丄丙万丈上丄上丁, bool 一丕丝且丌业丕不业) { }

	private void 且专丙丆丙三三丝丐() { }

	private bool 丕丌丟丂万丒丝东丆(string 丕七东丅丁丙丐丛丗) { }

}
