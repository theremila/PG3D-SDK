namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::PixelLegends (144), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal class 丂三与丆丄东且丝丞
{
	public class 丄丘一丝东丛丛丂丐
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

		public 丄丘一丝东丛丛丂丐() { }

	}

	[JsonProperty("dn")]
	internal string DefaultLoadout; //Field offset: 0x10
	[JsonProperty("ml")]
	internal Dictionary<String, 丄丘一丝东丛丛丂丐> ModeLoadouts; //Field offset: 0x18
	[JsonProperty("cl")]
	internal Dictionary<String, 丑不丑且丞丞与丌丞> CharLoadouts; //Field offset: 0x20

	public 丂三与丆丄东且丝丞() { }

}
