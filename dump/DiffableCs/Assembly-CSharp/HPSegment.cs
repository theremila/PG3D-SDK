//Type is in global namespace

public class HPSegment
{
	public string Name; //Field offset: 0x10
	[Range(0, 1)]
	public float Progress; //Field offset: 0x18
	public UIWidget ProgressWidget; //Field offset: 0x20
	public UIWidget DamageWidget; //Field offset: 0x28
	public GameObject DamageParent; //Field offset: 0x30
	public UILabel DamageLabel; //Field offset: 0x38
	public int MaxHealth; //Field offset: 0x40

	public HPSegment() { }

}
