namespace PGCompany.NewWeaponSystem.Components;

[DisallowMultipleComponent]
public sealed class BlindWeaponComponent : WeaponComponent
{
	[Header("Blind Effect")]
	[SerializeField]
	[Tooltip("Which Player_move_c.PlayerEffect to send to the victim (e.g. blindBrownSand).")]
	private 丙不丄丗丐丗东与三 blindEffect; //Field offset: 0x58
	[SerializeField]
	[Tooltip("How long the blind effect lasts on the victim, in seconds.")]
	private float isBlindEffectTime; //Field offset: 0x5C

	internal 丙不丄丗丐丗东与三 丘丏丈丂丈上三七且
	{
		internal get { } //Length: 4
	}

	public float 丞丆丅丂下丂丈与业
	{
		 get { } //Length: 6
	}

	public BlindWeaponComponent() { }

	public float get_IsBlindEffectTime() { }

	internal void 丕丟丌丁丌上丐丗丆(GameObject 上世业且丁丝且丆丘, string 一丐丅世丑丑丙丞且, float 丈丅三丗丘丅上东与, PixelView 万与万丐丅一下丌丌) { }

	internal 丙不丄丗丐丗东与三 东且业世丛万丞三丟() { }

}
