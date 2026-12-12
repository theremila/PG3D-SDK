namespace PGCompany.DataObjects;

[一七七丙丕丘丏东下(ConfigId::HideFromMonster (179), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal class 丄丛一丐丘丐一业丁
{
	public class 上万丟丆丌丆丆丆丝
	{
		[JsonProperty("ta")]
		internal float timerBeforeActivation; //Field offset: 0x10
		[JsonProperty("rg")]
		internal float range; //Field offset: 0x14
		[JsonProperty("bm")]
		internal float bonusMonsterSpeed; //Field offset: 0x18
		[JsonProperty("d")]
		internal float duration; //Field offset: 0x1C
		[JsonProperty("cb")]
		internal float cooldownBetweenActions; //Field offset: 0x20

		public 上万丟丆丌丆丆丆丝() { }

	}

	public class 丟一且丁三丟丝丛丂
	{
		[JsonProperty("al")]
		internal string alive; //Field offset: 0x10
		[JsonProperty("dd")]
		internal string dead; //Field offset: 0x18

		public 丟一且丁三丟丝丛丂() { }

	}

	[JsonProperty("m")]
	internal float matchTime; //Field offset: 0x10
	[JsonProperty("f")]
	internal float flaskOpenTimer; //Field offset: 0x14
	[JsonProperty("t")]
	internal int tasksPerPlayer; //Field offset: 0x18
	[JsonProperty("k")]
	internal float killDistance; //Field offset: 0x1C
	[JsonProperty("c")]
	internal float crewMemberSpeed; //Field offset: 0x20
	[JsonProperty("ms")]
	internal float monsterSpeed; //Field offset: 0x24
	[JsonProperty("cv")]
	internal float crewVisiblityRange; //Field offset: 0x28
	[JsonProperty("mv")]
	internal float monsterVisiblityRange; //Field offset: 0x2C
	[JsonProperty("mf")]
	internal int monsterFieldOfView; //Field offset: 0x30
	[JsonProperty("mtr")]
	internal float minTimeForReward; //Field offset: 0x34
	[JsonProperty("gs")]
	internal float ghostSpeed; //Field offset: 0x38
	[JsonProperty("b")]
	internal float boost; //Field offset: 0x3C
	[JsonProperty("bt")]
	internal float boostTime; //Field offset: 0x40
	[JsonProperty("bcd")]
	internal float boostCd; //Field offset: 0x44
	[JsonProperty("mts")]
	internal Dictionary<String, 上万丟丆丌丆丆丆丝> mutations; //Field offset: 0x48
	[JsonProperty("r")]
	internal Dictionary<String, 丟一且丁三丟丝丛丂> rewards; //Field offset: 0x50

	public 丄丛一丐丘丐一业丁() { }

}
