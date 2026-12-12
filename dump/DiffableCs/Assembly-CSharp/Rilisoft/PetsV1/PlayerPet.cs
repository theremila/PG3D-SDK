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
	private 丑丑丗丂丝丗丕三专 _pointsContainer; //Field offset: 0x34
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

	public PlayerPet(PlayerPet 世丘且七丗专丌丘丝) { }

	public int get_ExistsPoints() { }

	public PetInfo get_Info() { }

	public string get_InfoId() { }

	public long get_NameTimestamp() { }

	public int get_UpgradeIndex() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public void set_ExistsPoints(int 丞丟丙丅下万丒丙七) { }

	public void set_InfoId(string 丞丟丙丅下万丒丙七) { }

	public void set_NameTimestamp(long 丞丟丙丅下万丒丙七) { }

	public void set_UpgradeIndex(int 丞丟丙丅下万丒丙七) { }

	public static PlayerPet 上丑专丑丛丂丟专七(PlayerPet 世丘且七丗专丌丘丝) { }

	public static PlayerPet 丏丑不下丂丂丌不万(string 三丄丛丛丌丂三丂丏, Dictionary<String, Object> 上丗丝万七丅丏万且) { }

	public static Dictionary<String, Object> 丑业七丘丁丅七丑且(PlayerPet 世丘且七丗专丌丘丝) { }

}
