namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::Mutation (134), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal class 丐丁丒东丛丏丌丗丐
{
	public class 三丛与丘丗丘且丈丒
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

		public 三丛与丘丗丘且丈丒() { }

	}

	[JsonProperty("dn")]
	internal string DefaultLoadout; //Field offset: 0x10
	[JsonProperty("ml")]
	internal Dictionary<String, 三丛与丘丗丘且丈丒> ModeLoadouts; //Field offset: 0x18
	[JsonProperty("cl")]
	internal Dictionary<String, 丑不丑且丞丞与丌丞> CharLoadouts; //Field offset: 0x20

	public 丐丁丒东丛丏丌丗丐() { }

}
