namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::Mutation (134), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal class 丟万丝业且丛丙丗上
{
	public class 丑丗丒丕丏东世丑丕
	{
		[JsonProperty("mp")]
		internal string ModePresetName; //Field offset: 0x10
		[JsonProperty("mst")]
		internal double MutationStartTime; //Field offset: 0x18
		[JsonProperty("msq")]
		internal int MutantStartQuantity; //Field offset: 0x20
		[JsonProperty("mit")]
		internal double MutantImmortalTime; //Field offset: 0x28
		[JsonProperty("rt")]
		internal double RespawnTime; //Field offset: 0x30
		[JsonProperty("ct")]
		internal double ChoosingTime; //Field offset: 0x38
		[JsonProperty("spt")]
		internal double SuicidePenaltyTime; //Field offset: 0x40
		[JsonProperty("mt")]
		internal double MatchTime; //Field offset: 0x48
		[JsonProperty("cp")]
		internal string CharPresetID; //Field offset: 0x50

		public 丑丗丒丕丏东世丑丕() { }

	}

	[JsonProperty("dn")]
	internal string DefaultLoadout; //Field offset: 0x10
	[JsonProperty("ml")]
	internal Dictionary<String, 丑丗丒丕丏东世丑丕> ModeLoadouts; //Field offset: 0x18
	[JsonProperty("cl")]
	internal Dictionary<String, 丕专不丛丕丂丈丕丝> CharLoadouts; //Field offset: 0x20

	public 丟万丝业且丛丙丗上() { }

}
