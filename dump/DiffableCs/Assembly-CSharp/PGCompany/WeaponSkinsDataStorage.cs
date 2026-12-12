namespace PGCompany;

internal sealed class WeaponSkinsDataStorage : ScriptableObject
{
	public struct WeaponToSkinsData
	{
		[SerializeField]
		internal int weaponIndex; //Field offset: 0x0
		[SerializeField]
		internal List<Int32> skinIndexes; //Field offset: 0x8

	}

	internal const string RESOURCE_PATH; //Field offset: 0x0
	internal const string PreloadSetId; //Field offset: 0x0
	private const float MissRetrySeconds; //Field offset: 0x0
	private static float _missAt; //Field offset: 0x0
	private static WeaponSkinsDataStorage _instance; //Field offset: 0x8
	[SerializeField]
	internal List<WeaponToSkinsData> WeaponToSkinsDatas; //Field offset: 0x18
	private Dictionary<Int32, List`1<Int32>> _weaponIndexToSkinIndexes; //Field offset: 0x20

	internal static WeaponSkinsDataStorage Instance
	{
		internal get { } //Length: 768
	}

	private static WeaponSkinsDataStorage() { }

	public WeaponSkinsDataStorage() { }

	internal static WeaponSkinsDataStorage get_Instance() { }

	internal List<Int32> 与丘丕丏上丂丄丈东(int 不丒下丕丑七丈丘下) { }

	private static WeaponSkinsDataStorage 业丞丁不丟丛东东不() { }

	private void 丝丞丄下丝且丞丙丒() { }

}
