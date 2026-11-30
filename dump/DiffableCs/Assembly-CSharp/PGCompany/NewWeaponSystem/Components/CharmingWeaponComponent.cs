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

	public float 丂丂丌丘丈丅且丝业
	{
		 get { } //Length: 6
	}

	public float 上丞丝丁不丌丙不上
	{
		 get { } //Length: 6
	}

	public CharmingWeaponComponent() { }

	public float get_CharmMultiplier() { }

	public float get_CharmTime() { }

	private bool 上丕丛丞上一丞丄丅(GameObject 下丑丞丛丛丏世丐丆, string 丄万上丆与丘且一丆, float 与丒丘一丌不万万丘, float 丕丝丗七东且不丝下, PixelView 专丝丂丞丄丟一专丁) { }

	internal void 不丁与丘业一三丆七(GameObject 下丑丞丛丛丏世丐丆, string 丄万上丆与丘且一丆, float 东丂丕丑丕下丏三丌, PixelView 专丝丂丞丄丟一专丁) { }

}
