namespace PGCompany.Sources.Scripts.ScriptableObjects;

public struct CriticalShootEffectData
{
	[Range(1, 100)]
	[Tooltip("Percentage how many times should the crit particle be increased")]
	public float percentToChangeSize; //Field offset: 0x0
	[Tooltip("Distance when should use this size")]
	public float distanceForUseSize; //Field offset: 0x4

}
