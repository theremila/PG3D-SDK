namespace PGCompany.NewWeaponSystem.Components;

[DisallowMultipleComponent]
public sealed class StunWeaponComponent : WeaponComponent
{
	[Header("Stun AOE")]
	[SerializeField]
	[Tooltip("Radius around the hit point in which targets get slowed.")]
	private float stunRadius; //Field offset: 0x58
	[SerializeField]
	[Tooltip("How long the slowdown lasts, in seconds.")]
	private float stunTime; //Field offset: 0x5C
	[Range(0.01, 10)]
	[SerializeField]
	[Tooltip("Slowdown speed multiplier. <1 slows, >1 speeds up.")]
	private float stunCoeff; //Field offset: 0x60

	public float 万丕丘世万丏丛丟丞
	{
		 get { } //Length: 6
	}

	public float 上丗三万七丗丕丞丛
	{
		 get { } //Length: 6
	}

	public float 丛丗东且丅七丂万不
	{
		 get { } //Length: 6
	}

	public StunWeaponComponent() { }

	public float get_StunCoeff() { }

	public float get_StunRadius() { }

	public float get_StunTime() { }

	internal void 丗丑七丟丐丝丐业一(Vector3 东三三丗七业东世专) { }

	private void 丛丘东且不且业专且(东与一丈丄丅丒丟丁 一丙丈丅丑一世丛丑) { }

}
