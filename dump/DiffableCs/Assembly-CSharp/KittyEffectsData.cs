//Type is in global namespace

[CreateAssetMenu(fileName = "KittyEffectsData", menuName = "ScriptableObjects/Campaign_5chapter/KittyEffectsData")]
internal class KittyEffectsData : ScriptableObject
{
	public float slowDownCoef; //Field offset: 0x18
	public float effectsTime; //Field offset: 0x1C
	[Header("DoT")]
	public bool useDot; //Field offset: 0x20
	public float dotTickDamage; //Field offset: 0x24
	public float dotTickInterval; //Field offset: 0x28

	public KittyEffectsData() { }

}
