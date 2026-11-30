namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::PlantTheBomb (129), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal class 丞与不丂丈丕丐东丈
{
	public class 七丌丑丛且丅丁三下
	{
		[JsonProperty("rt")]
		internal double roundTime; //Field offset: 0x10
		[JsonProperty("rwl")]
		internal int roundWinLimit; //Field offset: 0x18
		[JsonProperty("pat")]
		internal bool plantingAllTeams; //Field offset: 0x1C
		[JsonProperty("orl")]
		internal bool oneRoundOneLife; //Field offset: 0x1D
		[JsonProperty("prd")]
		internal double plantTeamRespawnDelay; //Field offset: 0x20
		[JsonProperty("drd")]
		internal double disposalTeamRespawnDelay; //Field offset: 0x28
		[JsonProperty("be")]
		internal double bombExplosionTimer; //Field offset: 0x30
		[JsonProperty("bp")]
		internal double bombPlantingTime; //Field offset: 0x38
		[JsonProperty("bd")]
		internal double bombDisposalTime; //Field offset: 0x40
		[JsonProperty("rd")]
		internal double resultsDelay; //Field offset: 0x48
		[JsonProperty("sd")]
		internal double showMessageDelay; //Field offset: 0x50

		public 七丌丑丛且丅丁三下() { }

	}

	[JsonProperty("dn")]
	internal string defaultLoadout; //Field offset: 0x10
	[JsonProperty("l")]
	internal Dictionary<String, 七丌丑丛且丅丁三下> loadouts; //Field offset: 0x18

	public 丞与不丂丈丕丐东丈() { }

}
