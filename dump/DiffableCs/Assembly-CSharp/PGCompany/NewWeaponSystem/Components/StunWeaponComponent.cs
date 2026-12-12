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

	public float 一下且东丆七丅与专
	{
		 get { } //Length: 6
	}

	public float 万丕且丙专且不专丘
	{
		 get { } //Length: 6
	}

	public float 世七丛丞三专且且世
	{
		 get { } //Length: 6
	}

	public StunWeaponComponent() { }

	public float get_StunCoeff() { }

	public float get_StunRadius() { }

	public float get_StunTime() { }

	internal void 下丏与三下七丆丗丑(Vector3 世与七不业不三与丐) { }

	private void 丟丌下丛丏七丙丗丏(世一世丝三丅丗东丏 丈丟丝丙上丒丙丅丏) { }

}
