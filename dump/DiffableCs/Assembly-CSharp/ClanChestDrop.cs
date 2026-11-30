//Type is in global namespace

public class ClanChestDrop
{
	[SerializeField]
	public int ChestId; //Field offset: 0x10
	[SerializeField]
	public List<ClanItem> ChestItems; //Field offset: 0x18
	[SerializeField]
	public int SeasonId; //Field offset: 0x20

	public ClanChestDrop() { }

}
