namespace PGCompany;

[一七七丙丕丘丏东下(ConfigId::PluginPhoton (128), 丝丐东不丟丏丒与丟::NewtonSoftJson (1), True)]
internal sealed class 丏丁七一丑万丈丈下
{
	public sealed class 专丗丙业丂丏丟丘丄
	{
		[JsonProperty("c")]
		internal int Cooldown; //Field offset: 0x10
		[JsonProperty("d")]
		internal int Duration; //Field offset: 0x14

		public 专丗丙业丂丏丟丘丄() { }

	}

	public sealed class 丘丑丄丞下丙与丒与
	{
		[JsonProperty("sm")]
		internal float SpeedModiff; //Field offset: 0x10
		[JsonProperty("ls")]
		internal float LengthShot; //Field offset: 0x14
		[JsonProperty("ss")]
		internal float SpeedShot; //Field offset: 0x18
		[JsonProperty("fr")]
		internal float FireRate; //Field offset: 0x1C
		[JsonProperty("ac")]
		internal int AmmoInClip; //Field offset: 0x20
		[JsonProperty("ma")]
		internal int MaxAmmo; //Field offset: 0x24
		[JsonProperty("im")]
		internal bool IsMeele; //Field offset: 0x28
		[JsonProperty("ism")]
		internal bool IsShootMeele; //Field offset: 0x29
		[JsonProperty("md")]
		internal float MaxDps; //Field offset: 0x2C

		public 丘丑丄丞下丙与丒与() { }

	}

	[JsonProperty("bv")]
	internal int balanceVersion; //Field offset: 0x10
	[JsonProperty("w")]
	internal Dictionary<Int32, 丘丑丄丞下丙与丒与> weapons; //Field offset: 0x18
	[JsonProperty("g")]
	internal Dictionary<String, 专丗丙业丂丏丟丘丄> gadgets; //Field offset: 0x20
	[JsonProperty("mh")]
	internal float maxHealth; //Field offset: 0x28
	[JsonProperty("mhb")]
	internal float maxHealthBattleRoyale; //Field offset: 0x2C
	[JsonProperty("mhs")]
	internal float maxHealthSiege; //Field offset: 0x30
	[JsonProperty("ma")]
	internal float maxArmor; //Field offset: 0x34
	[JsonProperty("mab")]
	internal float maxArmorBattleRoyale; //Field offset: 0x38
	[JsonProperty("d")]
	internal float maxDPS; //Field offset: 0x3C
	[JsonProperty("db")]
	internal float maxDpsBR; //Field offset: 0x40
	[JsonProperty("hm")]
	internal float damageHeadshotMultiplier; //Field offset: 0x44
	[JsonProperty("mv")]
	internal int maxVersionPlugin; //Field offset: 0x48
	[JsonProperty("th")]
	internal int timeToHidePlugin; //Field offset: 0x4C
	[JsonProperty("tcl")]
	internal int minTimeToCloseRoom; //Field offset: 0x50
	[JsonProperty("tcm")]
	internal int maxTimeToCloseRoom; //Field offset: 0x54

	public 丏丁七一丑万丈丈下() { }

}
