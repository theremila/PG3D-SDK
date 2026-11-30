namespace Rilisoft;

public class PetDrop
{
	[SerializeField]
	public int Max; //Field offset: 0x10
	[SerializeField]
	public int Min; //Field offset: 0x14
	[SerializeField]
	internal ItemRarity Rarity; //Field offset: 0x18
	[SerializeField]
	public int SlotsCount; //Field offset: 0x1C

	public PetDrop() { }

}
