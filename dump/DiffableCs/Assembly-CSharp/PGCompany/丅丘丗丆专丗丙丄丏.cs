namespace PGCompany;

internal class 丅丘丗丆专丗丙丄丏
{
	public class BuildingsDataContainer
	{
		[JsonProperty("i")]
		internal List<PlaceableItemProperties> PlaceableItems; //Field offset: 0x10
		[JsonProperty("f")]
		internal List<RootBuildingLevelData> Fort; //Field offset: 0x18
		[JsonProperty("t")]
		internal List<RootBuildingLevelData> Tank; //Field offset: 0x20
		[JsonProperty("c")]
		internal CommonData CommonData; //Field offset: 0x28
		[JsonProperty("cp")]
		internal 丄丗丌业上丈丅丏丄 CustomProperties; //Field offset: 0x30

		public BuildingsDataContainer() { }

	}

	public class CommonData
	{
		[JsonConverter(typeof(丑丗与且丞丄丌业丞))]
		[JsonProperty("us")]
		internal 上丕丂业丈丐七丆上 UpgradeSpeedUpPrice; //Field offset: 0x10

		public CommonData() { }

	}

	public class RootBuildingLevelData
	{
		[JsonConverter(typeof(世七丟丘丙丞丒丞丝))]
		[JsonProperty("p")]
		internal 丑丑丗丂丝丗丕三专 pointsForThisLevel; //Field offset: 0x10
		[JsonConverter(typeof(世七丟丘丙丞丒丞丝))]
		[JsonProperty("e")]
		internal 丑丑丗丂丝丗丕三专 buldEnergy; //Field offset: 0x18
		[JsonConverter(typeof(世七丟丘丙丞丒丞丝))]
		[JsonProperty("s")]
		internal 丑丑丗丂丝丗丕三专 buldSlots; //Field offset: 0x20

		public RootBuildingLevelData() { }

	}

	public class 丄丗丌业上丈丅丏丄
	{
		[JsonProperty("HPGenerator")]
		internal List<Single> HPGenerator; //Field offset: 0x10
		[JsonProperty("HPFortGateObject")]
		internal List<Single> HPFortGateObject; //Field offset: 0x18
		[JsonProperty("HPFortChestObject")]
		internal List<Single> HPFortChestObject; //Field offset: 0x20
		[JsonProperty("HPClanTankBase")]
		internal List<Single> HPClanTankBase; //Field offset: 0x28
		[JsonProperty("MobHPCoeff")]
		internal List<Single> MobHPCoeff; //Field offset: 0x30
		[JsonProperty("MobDMGCoeff")]
		internal List<Single> MobDMGCoeff; //Field offset: 0x38

		public 丄丗丌业上丈丅丏丄() { }

	}


	public 丅丘丗丆专丗丙丄丏() { }

}
