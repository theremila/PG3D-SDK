namespace PGCompany;

internal class 上一丒专上丏丆丑东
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
		internal 东且不丞丑丗丒丟丄 CustomProperties; //Field offset: 0x30

		public BuildingsDataContainer() { }

	}

	public class CommonData
	{
		[JsonConverter(typeof(与丁丄丕丘上丁业丏))]
		[JsonProperty("us")]
		internal 丂七丙丟丛东丄丑丑 UpgradeSpeedUpPrice; //Field offset: 0x10

		public CommonData() { }

	}

	public class RootBuildingLevelData
	{
		[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
		[JsonProperty("p")]
		internal 丁丕三丟业丟七专不 pointsForThisLevel; //Field offset: 0x10
		[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
		[JsonProperty("e")]
		internal 丁丕三丟业丟七专不 buldEnergy; //Field offset: 0x18
		[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
		[JsonProperty("s")]
		internal 丁丕三丟业丟七专不 buldSlots; //Field offset: 0x20

		public RootBuildingLevelData() { }

	}

	public class 东且不丞丑丗丒丟丄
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

		public 东且不丞丑丗丒丟丄() { }

	}


	public 上一丒专上丏丆丑东() { }

}
