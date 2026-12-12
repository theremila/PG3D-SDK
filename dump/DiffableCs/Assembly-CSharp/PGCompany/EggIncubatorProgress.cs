namespace PGCompany;

public class EggIncubatorProgress
{
	[SerializeField]
	public string DataId; //Field offset: 0x10
	[SerializeField]
	public int Id; //Field offset: 0x18
	[SerializeField]
	public long IncubationStart; //Field offset: 0x20
	public int IncubationTime; //Field offset: 0x28
	[SerializeField]
	public bool IsReady; //Field offset: 0x2C
	[Obsolete]
	[SerializeField]
	public int Rating; //Field offset: 0x30
	[Obsolete]
	[SerializeField]
	public int Wins; //Field offset: 0x34

	public int DataServerId
	{
		 get { } //Length: 94
	}

	public EggIncubatorProgress() { }

	public EggIncubatorProgress(string 丒一丗丏丏业丑丑丟, int 不丅丈业丙丆不丑丂) { }

	public int get_DataServerId() { }

	public virtual string ToString() { }

	internal static EggIncubatorProgress 丏丑不下丂丂丌不万(Dictionary<String, Object> 上丗丝万七丅丏万且) { }

	internal static Dictionary<String, Object> 丑业七丘丁丅七丑且(EggIncubatorProgress 丂丆丘万丐丂丘丂丟) { }

}
