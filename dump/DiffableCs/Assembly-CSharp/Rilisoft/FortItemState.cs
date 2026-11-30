namespace Rilisoft;

public class FortItemState
{
	[SerializeField]
	public bool Crafted; //Field offset: 0x10
	[SerializeField]
	public 三丆丑与世丐丞丏丆 CraftSlot; //Field offset: 0x14
	[SerializeField]
	public int CraftStarted; //Field offset: 0x18
	[SerializeField]
	public int CraftStartedV2; //Field offset: 0x1C
	[SerializeField]
	public int ItemCount; //Field offset: 0x20
	[SerializeField]
	public string ItemId; //Field offset: 0x28
	[SerializeField]
	public int PartsExists; //Field offset: 0x30
	[SerializeField]
	public bool WasShown; //Field offset: 0x34

	public FortItemState() { }

}
