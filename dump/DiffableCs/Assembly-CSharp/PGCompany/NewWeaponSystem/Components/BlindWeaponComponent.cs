namespace PGCompany.NewWeaponSystem.Components;

[DisallowMultipleComponent]
public sealed class BlindWeaponComponent : WeaponComponent
{
	[Header("Blind Effect")]
	[SerializeField]
	[Tooltip("Which Player_move_c.PlayerEffect to send to the victim (e.g. blindBrownSand).")]
	private 丄与下丞下下丄丏丟 blindEffect; //Field offset: 0x58
	[SerializeField]
	[Tooltip("How long the blind effect lasts on the victim, in seconds.")]
	private float isBlindEffectTime; //Field offset: 0x5C

	internal 丄与下丞下下丄丏丟 不丕丝丒业万下丟丟
	{
		internal get { } //Length: 4
	}

	public float 丏世东丛丐世万丅七
	{
		 get { } //Length: 6
	}

	public BlindWeaponComponent() { }

	public float get_IsBlindEffectTime() { }

	internal 丄与下丞下下丄丏丟 世丕丑丙三丁世与与() { }

	internal void 业丞上丌不丕丝业上(GameObject 下丑丞丛丛丏世丐丆, string 丄万上丆与丘且一丆, float 东丂丕丑丕下丏三丌, PixelView 专丝丂丞丄丟一专丁) { }

}
