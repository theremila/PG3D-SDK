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

	public EggIncubatorProgress(string 世丂丁丈一丈丄三三, int 丁丈丛世丆业丞丆丛) { }

	public int get_DataServerId() { }

	public virtual string ToString() { }

	internal static EggIncubatorProgress 丆三丅丙七丂丕丌万(Dictionary<String, Object> 丗不专下丒丗丞丝丄) { }

	internal static Dictionary<String, Object> 业三丒丏丗专丗与丁(EggIncubatorProgress 丗丂丙丟下且丂丏丝) { }

}
