//Type is in global namespace

internal sealed class PlayerData
{
	public class Accessory
	{
		[JsonProperty("type", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string Type; //Field offset: 0x10
		[JsonProperty("name", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string Name; //Field offset: 0x18
		[CanBeNull]
		[JsonProperty("skin", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string Skin; //Field offset: 0x20

		internal Accessory() { }

		internal Accessory(int 专万丁丌且丌万丟丘, string 丐下丄丆丏世丁一一 = null, string 丏专三丂上丞丕丒丕 = null) { }

	}

	[JsonProperty("w", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Dictionary<String, Int32> wincount; //Field offset: 0x10
	[JsonProperty("onl", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Dictionary<String, Object> online; //Field offset: 0x18
	[JsonProperty("scs", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Dictionary<Int32, Int32> scores; //Field offset: 0x20
	[JsonProperty("asc", NullValueHandling = NullValueHandling::Ignore (1))]
	internal List<Accessory> accessories; //Field offset: 0x28
	[JsonProperty("s", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string Skin; //Field offset: 0x30
	[JsonProperty("sh", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string SkinHash; //Field offset: 0x38
	[JsonProperty("a", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string Avatar; //Field offset: 0x40
	[JsonProperty("pui", NullValueHandling = NullValueHandling::Ignore (1))]
	internal int PortraitItemIndex; //Field offset: 0x48
	[JsonProperty("pfui", NullValueHandling = NullValueHandling::Ignore (1))]
	internal int PortraitFrameItemIndex; //Field offset: 0x4C
	[JsonProperty("pbui", NullValueHandling = NullValueHandling::Ignore (1))]
	internal int ProfileBackgroundItemIndex; //Field offset: 0x50
	[JsonProperty("cn", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string ClanName; //Field offset: 0x58
	[JsonProperty("cl", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string ClanLogo; //Field offset: 0x60
	[JsonProperty("clh", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string ClanLogoHash; //Field offset: 0x68
	[JsonProperty("ic", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> IdClan; //Field offset: 0x70
	[JsonProperty("cci", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> ClanCreatorId; //Field offset: 0x78
	[JsonProperty("cv", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> ClanVersion; //Field offset: 0x80
	[JsonProperty("crn", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> ClanRank; //Field offset: 0x88
	[JsonProperty("crl", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> ClanRole; //Field offset: 0x90
	[JsonProperty("n", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string Nick; //Field offset: 0x98
	[JsonProperty("f", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> Friends; //Field offset: 0xA0
	[JsonProperty("rl", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> Role; //Field offset: 0xA8
	[JsonProperty("lv", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> Level; //Field offset: 0xB0
	[JsonProperty("c", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> Cups; //Field offset: 0xB8
	[JsonProperty("li", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> LeagueId; //Field offset: 0xC0
	[JsonProperty("if", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> IdFacebook; //Field offset: 0xC8
	[JsonProperty("v", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string Version; //Field offset: 0xD0
	[JsonProperty("isl", NullValueHandling = NullValueHandling::Ignore (1))]
	internal bool IsSeasonLobby; //Field offset: 0xD8
	[JsonProperty("ll", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> LobbyLikes; //Field offset: 0xDC
	[JsonProperty("l", NullValueHandling = NullValueHandling::Ignore (1))]
	internal List<String> Lobby; //Field offset: 0xE8
	[JsonProperty("wc", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> WeaponsCount; //Field offset: 0xF0
	[JsonProperty("gc", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> GadgetsCount; //Field offset: 0xF8
	[JsonProperty("pc", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> PetsCount; //Field offset: 0x100
	[JsonProperty("avc", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> AvatarsCount; //Field offset: 0x108
	[JsonProperty("sc", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> SetsCount; //Field offset: 0x110
	[JsonProperty("ldt", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> LastOnlineTime; //Field offset: 0x118
	[JsonProperty("tws", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> TotalWins; //Field offset: 0x120
	[JsonProperty("ws", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> Wins; //Field offset: 0x128
	[JsonProperty("kl", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> Kills; //Field offset: 0x130
	[JsonProperty("ac", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Single> Accuracy; //Field offset: 0x138
	[JsonProperty("klr", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Single> Killrate; //Field offset: 0x140
	[JsonProperty("hds", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> Headshots; //Field offset: 0x148
	[JsonProperty("ms", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> Matches; //Field offset: 0x150
	[JsonProperty("wns", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> Winstreaks; //Field offset: 0x158
	[JsonProperty("kls", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> Killstreaks; //Field offset: 0x160
	[JsonProperty("sws", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> SeasonWins; //Field offset: 0x168
	[JsonProperty("skl", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> SeasonKills; //Field offset: 0x170
	[JsonProperty("sac", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Single> SeasonAccuracy; //Field offset: 0x178
	[JsonProperty("sklr", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Single> SeasonKillrate; //Field offset: 0x180
	[JsonProperty("sms", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> SeasonMatches; //Field offset: 0x188
	[JsonProperty("swns", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> SeasonWinstreaks; //Field offset: 0x190
	[JsonProperty("pw", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> PrimaryWeaponIndex; //Field offset: 0x198
	[JsonProperty("bw", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> BackupWeaponIndex; //Field offset: 0x1A0
	[JsonProperty("mw", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> MeleeWeaponIndex; //Field offset: 0x1A8
	[JsonProperty("spw", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> SpecialWeaponIndex; //Field offset: 0x1B0
	[JsonProperty("snw", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> SniperWeaponIndex; //Field offset: 0x1B8
	[JsonProperty("prw", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> PremiumWeaponIndex; //Field offset: 0x1C0
	[JsonProperty("pt", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> PetIndex; //Field offset: 0x1C8
	[JsonProperty("rd", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Int32> RegistrationDate; //Field offset: 0x1D0
	[JsonProperty("va", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<Boolean> HasVeteranAchievement; //Field offset: 0x1D8
	internal PlayerStats GmhTournamentStats; //Field offset: 0x1E0
	[JsonProperty("gmhd", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string GmhTournamentData; //Field offset: 0x1E8

	internal Nullable<Int32> ArmorIndex
	{
		internal get { } //Length: 414
	}

	internal bool HasPortrait
	{
		internal get { } //Length: 104
	}

	internal bool HasPortraitFrame
	{
		internal get { } //Length: 104
	}

	internal bool HasProfileBackground
	{
		internal get { } //Length: 104
	}

	public PlayerData() { }

	internal Nullable<Int32> get_ArmorIndex() { }

	internal bool get_HasPortrait() { }

	internal bool get_HasPortraitFrame() { }

	internal bool get_HasProfileBackground() { }

}
