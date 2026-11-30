namespace Rilisoft;

public class EggDrop
{
	[SerializeField]
	public int HatchingTime; //Field offset: 0x10
	[SerializeField]
	public List<PetDrop> PetDrops; //Field offset: 0x18
	[SerializeField]
	public float ProcChance; //Field offset: 0x20
	[SerializeField]
	public EggRarity Rarity; //Field offset: 0x24
	[SerializeField]
	public int SpeedUpPrice; //Field offset: 0x28

	public string SpeedUpCurrency
	{
		 get { } //Length: 82
	}

	public EggDrop() { }

	public string get_SpeedUpCurrency() { }

}
