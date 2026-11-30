namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::PixelLegends (144), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal class 丝丑三丌万三丕与丟
{
	public class 丈丈一世丞业丏丅丅
	{
		[JsonProperty("mp")]
		internal string ModePresetName; //Field offset: 0x10
		[JsonProperty("sct")]
		internal double StartChoosingTime; //Field offset: 0x18
		[JsonProperty("it")]
		internal double ImmortalTime; //Field offset: 0x20
		[JsonProperty("rt")]
		internal double RespawnTime; //Field offset: 0x28
		[JsonProperty("ct")]
		internal double ChoosingTime; //Field offset: 0x30
		[JsonProperty("spt")]
		internal double SuicidePenaltyTime; //Field offset: 0x38
		[JsonProperty("mt")]
		internal double MatchTime; //Field offset: 0x40
		[JsonProperty("btcp")]
		internal string BlueTeamCharPresetID; //Field offset: 0x48
		[JsonProperty("rtcp")]
		internal string RedTeamCharPresetID; //Field offset: 0x50

		public 丈丈一世丞业丏丅丅() { }

	}

	[JsonProperty("dn")]
	internal string DefaultLoadout; //Field offset: 0x10
	[JsonProperty("ml")]
	internal Dictionary<String, 丈丈一世丞业丏丅丅> ModeLoadouts; //Field offset: 0x18
	[JsonProperty("cl")]
	internal Dictionary<String, 丕专不丛丕丂丈丕丝> CharLoadouts; //Field offset: 0x20

	public 丝丑三丌万三丕与丟() { }

}
