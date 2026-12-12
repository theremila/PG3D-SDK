namespace Rilisoft;

public class WeaponSkin
{
	internal enum 世不三不丄丏世丏七 : int
	{
		Non = 0,
		weaponskin_steam_revolver = 1,
		weaponskin_peacemaker = 2,
		weaponskin_acid_canon = 3,
		weaponskin_prototype = 4,
		weaponskin_toy_bomber = 5,
		weaponskin_antihero_rifle = 6,
		weaponskin_dragon_breath = 7,
		weaponskin_loud_piggy = 8,
		weaponskin_ghost_lantern = 9,
		weaponskin_shotgun_pistol = 10,
		weaponskin_secret_forces_rifle = 11,
		weaponskin_storm_hammer = 12,
		weaponskin_mega_gun = 13,
		weaponskin_anime_schtye = 14,
		weaponskin_neutralizer = 15,
		weaponskin_lab_oneshot = 16,
		weaponskin_future_police_rifle = 17,
	}

	private static Regex _regex; //Field offset: 0x0
	public 世不三不丄丏世丏七 serverID; //Field offset: 0x10
	public string Lkey; //Field offset: 0x18
	public int Price; //Field offset: 0x20
	public 上丕丗丑丂丈丗丌与 Currency; //Field offset: 0x24
	public RatingLeague ForLeague; //Field offset: 0x28
	public string ShaderName; //Field offset: 0x30
	public WeaponSkinTexture[] Textures; //Field offset: 0x38
	public String[] ToWeapons; //Field offset: 0x40

	public string Id
	{
		 get { } //Length: 83
	}

	private static WeaponSkin() { }

	public WeaponSkin() { }

	public string get_Id() { }

	public bool 丆丈与丅丙世一专丂(GameObject 丂丄丝丂业一丝丆丟) { }

	internal static WeaponSkin 丏三东丈丑丛丒丟丒(GameObject 丂丄丝丂业一丝丆丟, string 三丄丛丛丌丂三丂丏, int 丈丁不丟丅丙丌丄业, 上丕丗丑丂丈丗丌与 丕丑丂丛业丅东丐丙, string 丂丑丐丙不丒丂丑万) { }

	public bool 专万丙丟且一丛丈丆(GameObject 丂丄丝丂业一丝丆丟) { }

	public bool 业丈丟下丅世三丈丞(string 一丐丅世丑丑丙丞且) { }

	public static string 丛万与丞且丂三丂丞(string 丛万上丘丁世丂丒世) { }

}
