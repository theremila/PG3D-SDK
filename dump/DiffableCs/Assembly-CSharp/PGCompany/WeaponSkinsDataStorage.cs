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

	private static WeaponSkinsDataStorage 丆丕三丈丛业丂上丙() { }

	internal List<Int32> 专丐丁丌七七丁丏东(int 东业丒丌丐上东丝丅) { }

	private void 东不丞东丂不丄不丕() { }

}
