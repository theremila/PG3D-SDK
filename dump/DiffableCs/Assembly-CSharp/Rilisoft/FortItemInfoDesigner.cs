namespace Rilisoft;

public class FortItemInfoDesigner : MonoBehaviour
{
	[SerializeField]
	public FortItemBuff[] Buffs; //Field offset: 0x20
	[SerializeField]
	public string DescKey; //Field offset: 0x28
	[SerializeField]
	public bool Disable; //Field offset: 0x30
	[SerializeField]
	public string EffectLocKey; //Field offset: 0x38
	[SerializeField]
	public bool IsHidedItem; //Field offset: 0x40
	[SerializeField]
	public FortItemLockInfo[] Lockers; //Field offset: 0x48
	[SerializeField]
	public Material[] materials; //Field offset: 0x50
	[SerializeField]
	public string NameKey; //Field offset: 0x58
	[SerializeField]
	public bool NoDropParts; //Field offset: 0x60
	[SerializeField]
	public ItemRarity Rarity; //Field offset: 0x64
	[SerializeField]
	public List<三丆丑与世丐丞丏丆> slot; //Field offset: 0x68
	[SerializeField]
	public int SortOrder; //Field offset: 0x70

	public FortItemInfoDesigner() { }

}
