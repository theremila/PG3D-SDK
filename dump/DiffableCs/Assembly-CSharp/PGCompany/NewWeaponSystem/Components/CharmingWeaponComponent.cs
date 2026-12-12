namespace PGCompany.NewWeaponSystem.Components;

[DisallowMultipleComponent]
public sealed class CharmingWeaponComponent : WeaponComponent
{
	[Header("Charm Effect")]
	[SerializeField]
	[Tooltip("How long the charm lasts on the victim, in seconds.")]
	private float charmTime; //Field offset: 0x58
	[SerializeField]
	[Tooltip("Charm-strength multiplier. Pass-through into AdvancedEffects / PlayerEffectRPC.")]
	private float charmMultiplier; //Field offset: 0x5C

	public float 丂丝下专丈丑世丛丄
	{
		 get { } //Length: 6
	}

	public float 万丑丌世丑丟丒上丄
	{
		 get { } //Length: 6
	}

	public CharmingWeaponComponent() { }

	public float get_CharmMultiplier() { }

	public float get_CharmTime() { }

	internal void 丐丝丛丞丘丘万丂下(GameObject 上世业且丁丝且丆丘, string 一丐丅世丑丑丙丞且, float 丈丅三丗丘丅上东与, PixelView 万与万丐丅一下丌丌) { }

	private bool 丗丐丅丑一业丌丆丌(GameObject 上世业且丁丝且丆丘, string 一丐丅世丑丑丙丞且, float 丏一丒上丛丝丏三丌, float 丏丆丟一丅东丕东上, PixelView 万与万丐丅一下丌丌) { }

}
