//Type is in global namespace

public class LODsHolder : MonoBehaviour
{
	[Header("LOW LODS_______________")]
	[Header("уровни детализации [Range 0 - 1]")]
	public Single[] lowLodsLevels; //Field offset: 0x20
	[Header("размер лода по большей стороне")]
	public float lowLodsTargetSize; //Field offset: 0x28
	[Header("список лодов")]
	public GameObject[] LowLODs; //Field offset: 0x30
	[Header("MID LODS_______________")]
	[Header("                      _")]
	[Header("уровни детализации [Range 0 - 1]")]
	public Single[] MidLodsLevels; //Field offset: 0x38
	[Header("размер лода по большей стороне")]
	public float MidLodsTargetSize; //Field offset: 0x40
	[Header("список лодов")]
	public GameObject[] MidLODs; //Field offset: 0x48
	[Header("BIG LODS_______________")]
	[Header("уровни детализации [Range 0 - 1]")]
	[Header("                      _")]
	public Single[] BigLodsLevels; //Field offset: 0x50
	[Header("размер лода по большей стороне")]
	public float BigLodsTargetSize; //Field offset: 0x58
	[Header("список лодов")]
	public GameObject[] BigLODs; //Field offset: 0x60
	[Header("Вообще ВСЕ  ЛОДЫ")]
	public GameObject[] ALL_LODS; //Field offset: 0x68

	public LODsHolder() { }

}
