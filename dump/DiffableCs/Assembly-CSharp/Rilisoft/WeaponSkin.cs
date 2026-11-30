namespace Rilisoft;

public class WeaponSkin
{
	internal enum 丘丛世丛丛丟上丗丘 : int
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
	public 丘丛世丛丛丟上丗丘 serverID; //Field offset: 0x10
	public string Lkey; //Field offset: 0x18
	public int Price; //Field offset: 0x20
	public 且丑不丐丘丕上丕丟 Currency; //Field offset: 0x24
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

	public static string 一丗丕丘丙一丟丐三(string 东丈丐丄丌丁丐丕丛) { }

	internal static WeaponSkin 丈丛七丗丟丄丒丘世(GameObject 上且不丌万丒丛一丆, string 丟丝万丏丟丑丈丗业, int 丑与世丈专不丕丛丞, 且丑不丐丘丕上丕丟 丞东丙丄丑丈专丝丆, string 业七丛丕万丑丈且丌) { }

	public bool 下丏丟丟丅丄丙一三(string 丄万上丆与丘且一丆) { }

	public bool 与丌丛且世且专丈丒(GameObject 上且不丌万丒丛一丆) { }

	public bool 与丗不一丑丗丄丏丅(GameObject 上且不丌万丒丛一丆) { }

}
