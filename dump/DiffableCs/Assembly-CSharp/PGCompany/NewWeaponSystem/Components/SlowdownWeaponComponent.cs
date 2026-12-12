namespace PGCompany.NewWeaponSystem.Components;

[DisallowMultipleComponent]
public sealed class SlowdownWeaponComponent : WeaponComponent
{
	[Header("Slowdown")]
	[Range(0.01, 10)]
	[SerializeField]
	[Tooltip("Slowdown speed multiplier in [0.01..10]. <1 slows, >1 actually speeds up.")]
	private float slowdownCoeff; //Field offset: 0x58
	[SerializeField]
	[Tooltip("How long the slowdown lasts, in seconds.")]
	private float slowdownTime; //Field offset: 0x5C
	[SerializeField]
	[Tooltip("If ON, each hit pushes a new stack onto the victim (up to MaxStack) instead of overwriting the previous slow.")]
	private bool isSlowdownStack; //Field offset: 0x60
	[SerializeField]
	[Tooltip("Maximum number of stacked slowdown applications when IsSlowdownStack is ON.")]
	private int maxStack; //Field offset: 0x64

	public float 丂丘丕丕丆上万丘丆
	{
		 get { } //Length: 6
	}

	public int 丛与丁与丂丁丈丄业
	{
		 get { } //Length: 4
	}

	public bool 东丅不丞丝丑丞丏业
	{
		 get { } //Length: 5
	}

	public float 丝与业丏丁与丗丐一
	{
		 get { } //Length: 6
	}

	public SlowdownWeaponComponent() { }

	public bool get_IsSlowdownStack() { }

	public int get_MaxStack() { }

	public float get_SlowdownCoeff() { }

	public float get_SlowdownTime() { }

	internal void 世且不丕丟万世丐三(Player_move_c 丕东丒东三丆专三丐, 世一世丝三丅丗东丏 丈丟丝丙上丒丙丅丏, float 丈丅三丗丘丅上东与) { }

}
