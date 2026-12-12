namespace PGCompany.Matchmaking.Model;

[一七七丙丕丘丏东下(ConfigId::MMBots (147), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 与上丐三东且丗丂专
{
	public class 丁丐丛丄丁不与丌一
	{
		[JsonIgnore]
		private Int32[] 上丁上丅丆丌丒丟丌; //Field offset: 0x10
		[JsonProperty("p")]
		internal int primary; //Field offset: 0x18
		[JsonProperty("b")]
		internal int backup; //Field offset: 0x1C
		[JsonProperty("m")]
		internal int melee; //Field offset: 0x20
		[JsonProperty("sp")]
		internal int special; //Field offset: 0x24
		[JsonProperty("sn")]
		internal int sniper; //Field offset: 0x28
		[JsonProperty("h")]
		internal int heavy; //Field offset: 0x2C
		[JsonProperty("g")]
		internal int gadget; //Field offset: 0x30
		[JsonProperty("a")]
		internal int armor; //Field offset: 0x34

		[JsonIgnore]
		internal Int32[] 丗丕丈丆丅丒丈且三
		{
			internal get { } //Length: 175
		}

		public 丁丐丛丄丁不与丌一() { }

		internal Int32[] 七丙业丕世不丞万丗() { }

	}

	public class 丄丁三丒丒七丁丟丆
	{
		[JsonProperty("mnfa")]
		internal float minRandomValueForAim; //Field offset: 0x10
		[JsonProperty("mxfa")]
		internal float maxRandomValueForAim; //Field offset: 0x14
		[JsonProperty("ar")]
		internal int attackRange; //Field offset: 0x18
		[JsonProperty("rsmn")]
		internal int rotationSpeedMinSkirmish; //Field offset: 0x1C
		[JsonProperty("rsmx")]
		internal int rotationSpeedMaxSkirmish; //Field offset: 0x20
		[JsonProperty("d")]
		internal int dodge; //Field offset: 0x24
		[JsonProperty("dm")]
		internal int dodgeWithMelee; //Field offset: 0x28
		[JsonProperty("jd")]
		internal int jumpOnDodje; //Field offset: 0x2C
		[JsonProperty("jdm")]
		internal int jumpOnDodjeWithMelee; //Field offset: 0x30
		[JsonProperty("sd")]
		internal int straightDodje; //Field offset: 0x34
		[JsonProperty("st")]
		internal int switchOnTarget; //Field offset: 0x38
		[JsonProperty("stt")]
		internal int switchOnTargetWhenHaveTarget; //Field offset: 0x3C
		[JsonProperty("tmw")]
		internal int takeMeleeWeapon; //Field offset: 0x40
		[JsonProperty("gfb")]
		internal int goForBonus; //Field offset: 0x44
		[JsonProperty("rws")]
		internal int rotateWhenStand; //Field offset: 0x48
		[JsonProperty("cpt")]
		internal int choosePlayerAsTarget; //Field offset: 0x4C
		[JsonProperty("ds")]
		internal int doDamageOnShoot; //Field offset: 0x50
		[JsonProperty("cwr")]
		internal int changeWeaponOnReload; //Field offset: 0x54
		[JsonProperty("ps")]
		internal int pauseOnShoot; //Field offset: 0x58
		[JsonProperty("tg")]
		internal int throwGrenade; //Field offset: 0x5C

		public 丄丁三丒丒七丁丟丆() { }

	}

	public class 与上三丗专丙丗丄丂
	{
		[JsonProperty("id")]
		internal string id; //Field offset: 0x10
		[JsonProperty("el")]
		internal List<Int32> equipmentLoadouts; //Field offset: 0x18
		[JsonProperty("t")]
		internal List<Int32> AI_Tiers; //Field offset: 0x20
		[JsonProperty("d")]
		internal int default_AI; //Field offset: 0x28
		[JsonProperty("mnkr")]
		internal float MinKillrate; //Field offset: 0x2C
		[JsonProperty("mxkr")]
		internal float MaxKillrate; //Field offset: 0x30
		[JsonProperty("ic")]
		internal int InteractionsCount; //Field offset: 0x34
		[JsonProperty("c")]
		internal int Clans; //Field offset: 0x38

		public 与上三丗专丙丗丄丂() { }

	}

	[JsonProperty("dl")]
	internal string defaultLoadout; //Field offset: 0x10
	[JsonProperty("bpl")]
	internal List<与上三丗专丙丗丄丂> BotPresetsLoadouts; //Field offset: 0x18
	[JsonProperty("tl")]
	internal Dictionary<Int32, 丄丁三丒丒七丁丟丆> AI_TiersLoadouts; //Field offset: 0x20
	[JsonProperty("el")]
	internal Dictionary<Int32, 丁丐丛丄丁不与丌一> EquipmentLoadouts; //Field offset: 0x28
	[JsonProperty("cn")]
	internal List<String> ClanNames; //Field offset: 0x30
	[JsonProperty("n")]
	internal List<String> Names; //Field offset: 0x38
	[JsonProperty("a")]
	internal List<String> Avatars; //Field offset: 0x40
	[JsonProperty("sn")]
	internal List<String> SkinNames; //Field offset: 0x48

	public 与上丐三东且丗丂专() { }

}
