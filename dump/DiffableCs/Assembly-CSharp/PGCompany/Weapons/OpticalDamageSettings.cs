namespace PGCompany.Weapons;

public class OpticalDamageSettings : MonoBehaviour
{
	[Header("Search")]
	public float DetectionRange; //Field offset: 0x20
	[Header("Targeting Viewport Rect")]
	[Range(0, 1)]
	public float ViewportMinX; //Field offset: 0x24
	[Range(0, 1)]
	public float ViewportMinY; //Field offset: 0x28
	[Range(0, 1)]
	public float ViewportMaxX; //Field offset: 0x2C
	[Range(0, 1)]
	public float ViewportMaxY; //Field offset: 0x30
	[Header("Timing")]
	public bool UseShotCooldown; //Field offset: 0x34
	public float ShotCooldown; //Field offset: 0x38
	[Header("Chain")]
	public int MaxTargets; //Field offset: 0x3C
	public float ChainMaxHopDistance; //Field offset: 0x40
	public float ChainDelayBetweenTargets; //Field offset: 0x44
	[Header("Damage")]
	public float PrimaryDamageMultiplier; //Field offset: 0x48
	public float ChainDamageMultiplier; //Field offset: 0x4C
	[Header("VFX")]
	public string HitVfxName; //Field offset: 0x50

	public Rect 万丄丁丞丘丐丙下丅
	{
		 get { } //Length: 212
	}

	public OpticalDamageSettings() { }

	public Rect get_TargetingViewportRect() { }

}
