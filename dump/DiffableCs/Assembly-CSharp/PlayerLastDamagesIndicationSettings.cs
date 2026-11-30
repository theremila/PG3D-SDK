//Type is in global namespace

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/PlayerLastDamagesIndicationSettings", order = 1)]
internal sealed class PlayerLastDamagesIndicationSettings : ScriptableObject
{
	public Color BaseColor; //Field offset: 0x18
	public Color HeadshotColor; //Field offset: 0x28
	public Color CritColor; //Field offset: 0x38
	public Color SumColor; //Field offset: 0x48
	public Color BoundsColor; //Field offset: 0x58
	public float FloatingTime; //Field offset: 0x68
	public float FloatingEndDistance; //Field offset: 0x6C
	public float FloatingEndScale; //Field offset: 0x70
	public float BasePositionY; //Field offset: 0x74

	public PlayerLastDamagesIndicationSettings() { }

}
