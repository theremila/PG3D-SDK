namespace Rilisoft.PetsV1;

public class PlayerPet : ISerializationCallbackReceiver
{
	private PetInfo _info; //Field offset: 0x10
	[SerializeField]
	private string _infoId; //Field offset: 0x18
	[SerializeField]
	private long m_timestamp; //Field offset: 0x20
	public string PetName; //Field offset: 0x28
	[SerializeField]
	private int Points; //Field offset: 0x30
	private 丁丕三丟业丟七专不 _pointsContainer; //Field offset: 0x34
	private int upgradeIndex; //Field offset: 0x3C

	public int ExistsPoints
	{
		 get { } //Length: 11
		 set { } //Length: 69
	}

	public PetInfo Info
	{
		 get { } //Length: 107
	}

	public string InfoId
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public long NameTimestamp
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	public int UpgradeIndex
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public PlayerPet() { }

	public PlayerPet(PlayerPet 丌丅丂丕丐下丂丁丆) { }

	public int get_ExistsPoints() { }

	public PetInfo get_Info() { }

	public string get_InfoId() { }

	public long get_NameTimestamp() { }

	public int get_UpgradeIndex() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public void set_ExistsPoints(int 丞丟丟上七丗不下丐) { }

	public void set_InfoId(string 丞丟丟上七丗不下丐) { }

	public void set_NameTimestamp(long 丞丟丟上七丗不下丐) { }

	public void set_UpgradeIndex(int 丞丟丟上七丗不下丐) { }

	public static PlayerPet 丅七万丈下丄丗丗丈(PlayerPet 丌丅丂丕丐下丂丁丆) { }

	public static PlayerPet 丆三丅丙七丂丕丌万(string 丟丝万丏丟丑丈丗业, Dictionary<String, Object> 丗不专下丒丗丞丝丄) { }

	public static Dictionary<String, Object> 业三丒丏丗专丗与丁(PlayerPet 丌丅丂丕丐下丂丁丆) { }

}
