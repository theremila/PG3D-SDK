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

	public bool 丄下丏且一丁万丞世
	{
		 get { } //Length: 5
	}

	public float 丏不丁七上下且丈丛
	{
		 get { } //Length: 6
	}

	public int 丛专丐丈三丐丏丛丕
	{
		 get { } //Length: 4
	}

	public float 丟丛一丛丁上丑丟万
	{
		 get { } //Length: 6
	}

	public SlowdownWeaponComponent() { }

	public bool get_IsSlowdownStack() { }

	public int get_MaxStack() { }

	public float get_SlowdownCoeff() { }

	public float get_SlowdownTime() { }

	internal void 丄丝丏下丕丅丁丝丝(Player_move_c 丏丈东丄丁七丐丘丘, 东与一丈丄丅丒丟丁 一丙丈丅丑一世丛丑, float 东丂丕丑丕下丏三丌) { }

}
