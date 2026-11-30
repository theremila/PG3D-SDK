namespace PGCompany.DataObjects;

[丑丗丐丈下丂丑丕与(ConfigId::ClassSystem (135), 丑丕丏丕不丆丟丝下::NewtonSoftJson (1), True)]
internal class 世丛与世丐上丄丂丒
{
	public class 丂丘丂丏丛丈丕七万
	{
		[JsonProperty("ch")]
		internal string charID; //Field offset: 0x10
		[JsonProperty("n")]
		internal Dictionary<String, String> names; //Field offset: 0x18
		[JsonProperty("d")]
		internal Dictionary<String, String> descriptions; //Field offset: 0x20

		public 丂丘丂丏丛丈丕七万() { }

	}

	public class 且业丈丂世下丙与世
	{
		[JsonProperty("ch")]
		internal string charID; //Field offset: 0x10
		[JsonProperty("chc")]
		internal string charClass; //Field offset: 0x18
		[JsonProperty("av")]
		internal Nullable<Int32> avatarID; //Field offset: 0x20
		[JsonProperty("hp")]
		internal int hp; //Field offset: 0x28
		[JsonProperty("a")]
		internal int armor; //Field offset: 0x2C
		[JsonProperty("mw")]
		internal Nullable<Int32> mainWeaponID; //Field offset: 0x30
		[JsonProperty("mwd")]
		internal double MW_DMGcoef; //Field offset: 0x38
		[JsonProperty("mwh")]
		internal double MW_HeadshotCoef; //Field offset: 0x40
		[JsonProperty("sw")]
		internal Nullable<Int32> secondWeaponID; //Field offset: 0x48
		[JsonProperty("swd")]
		internal double SW_DMGcoef; //Field offset: 0x50
		[JsonProperty("swh")]
		internal double SW_HeadshotCoef; //Field offset: 0x58
		[JsonProperty("g")]
		internal Nullable<Int32> gadgetID; //Field offset: 0x60
		[JsonProperty("gc")]
		internal double gadgetCDCoef; //Field offset: 0x68
		[JsonProperty("sc")]
		internal double speedCoef; //Field offset: 0x70
		[JsonProperty("s")]
		internal double scale; //Field offset: 0x78
		[JsonProperty("jic")]
		internal double jumpImpulseCoef; //Field offset: 0x80
		[JsonProperty("h")]
		internal Nullable<Int32> hatID; //Field offset: 0x88
		[JsonProperty("m")]
		internal Nullable<Int32> maskID; //Field offset: 0x90
		[JsonProperty("c")]
		internal Nullable<Int32> capeID; //Field offset: 0x98
		[JsonProperty("b")]
		internal Nullable<Int32> bootsID; //Field offset: 0xA0
		[JsonProperty("p")]
		internal Nullable<Int32> petID; //Field offset: 0xA8
		[JsonProperty("g2")]
		internal Nullable<Int32> gadget2ID; //Field offset: 0xB0
		[JsonProperty("g2c")]
		internal double gadget2CDCoef; //Field offset: 0xB8

		public 且业丈丂世下丙与世() { }

	}

	[JsonProperty("dn")]
	internal string defaultLoadout; //Field offset: 0x10
	[JsonProperty("el")]
	internal Dictionary<String, 且业丈丂世下丙与世> enemiesLoadouts; //Field offset: 0x18
	[JsonProperty("ell")]
	internal Dictionary<String, 丂丘丂丏丛丈丕七万> enemiesLocalsLoadouts; //Field offset: 0x20

	public 世丛与世丐上丄丂丒() { }

}
