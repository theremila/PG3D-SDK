namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
internal class GameTaskActionSettings
{
	[JsonConverter(typeof(业万丁丗丄业丕万上))]
	[JsonProperty("type")]
	internal 与丆业专丁与丝丂丑 Type; //Field offset: 0x10
	[JsonProperty("version", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 Version; //Field offset: 0x14
	[JsonProperty("neededcount", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 NeededCount; //Field offset: 0x1C
	[JsonProperty(PropertyName = "intparam", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 IntParam; //Field offset: 0x24
	[JsonProperty(PropertyName = "strparam", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string StringParam; //Field offset: 0x30
	[JsonProperty(PropertyName = "itemRarity", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	[丘不丁丐丟一丑丐七(-1)]
	internal 丁丕三丟业丟七专不 ItemRarity; //Field offset: 0x38
	[JsonIgnore]
	internal int cellIndex; //Field offset: 0x40
	[JsonProperty(PropertyName = "permatch", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _perMatch; //Field offset: 0x44
	[JsonProperty(PropertyName = "perlife", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _perLife; //Field offset: 0x4C
	[DefaultValue(业与东丞七丛万且丝::None (100))]
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty(PropertyName = "gamemode", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 业与东丞七丛万且丝 GameMode; //Field offset: 0x54
	[JsonProperty(PropertyName = "gms", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<业与东丞七丛万且丝> GameModes; //Field offset: 0x58
	[JsonProperty(PropertyName = "isminigame", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal Nullable<Boolean> IsMiniGame; //Field offset: 0x60
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty(PropertyName = "cmpl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 上业七东一丘丞丄丄 Complexity; //Field offset: 0x64
	[JsonProperty(PropertyName = "map", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Map; //Field offset: 0x68
	[JsonProperty(PropertyName = "maps", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<String> Maps; //Field offset: 0x70
	[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
	[JsonProperty("inparty", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _inParty; //Field offset: 0x78
	[DefaultValue(CategoryNames::None (9990000))]
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty(PropertyName = "itemcategory", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal CategoryNames ItemCategory; //Field offset: 0x80
	[JsonProperty(PropertyName = "itemindex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 ItemIndex; //Field offset: 0x84
	[JsonProperty(PropertyName = "iobp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丒下且丟丌丗业丙丅 ItemObtainPlace; //Field offset: 0x8C
	[JsonProperty(PropertyName = "itemtype", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal OfferItemType ItemType; //Field offset: 0x90
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty(PropertyName = "modulecategory", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal ModuleCategory ModuleCategory; //Field offset: 0x94
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty(PropertyName = "moduletype", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal ModuleType ModuleType; //Field offset: 0x98
	[JsonProperty(PropertyName = "weaponsetid", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string WeaponSetId; //Field offset: 0xA0
	[DefaultValue(不上丗丞七丟丛万丄::None (99999))]
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty(PropertyName = "wpef", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 不上丗丞七丟丛万丄 WeaponEffect; //Field offset: 0xA8
	[DefaultValue(GadgetCategory::None (9990000))]
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty(PropertyName = "gadgetcategory", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal GadgetCategory GadgetCategory; //Field offset: 0xAC
	[JsonProperty(PropertyName = "shouldwin", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _shouldWin; //Field offset: 0xB0
	[JsonProperty(PropertyName = "matchresult", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal Nullable<Boolean> MatchResult; //Field offset: 0xB8
	[JsonProperty(PropertyName = "ndth", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _noDeath; //Field offset: 0xBC
	[JsonProperty(PropertyName = "ndmg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _noDamage; //Field offset: 0xC4
	[JsonProperty(PropertyName = "ntdmg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _notTakingDamage; //Field offset: 0xCC
	[JsonProperty(PropertyName = "nttdmg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _notTakingZoneDamage; //Field offset: 0xD4
	[JsonProperty(PropertyName = "inarow", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 _inARow; //Field offset: 0xDC
	[JsonProperty("isNoArmor", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _isNoArmor; //Field offset: 0xE4
	[JsonProperty(PropertyName = "rank", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	[丘不丁丐丟一丑丐七(-1)]
	internal 丁丕三丟业丟七专不 Rank; //Field offset: 0xEC
	[JsonProperty(PropertyName = "killinhead", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _killInHead; //Field offset: 0xF4
	[JsonProperty("isSelfInvisible", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _isSelfInvisible; //Field offset: 0xFC
	[JsonProperty("isZoomShot", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _isZoomShot; //Field offset: 0x104
	[JsonProperty("zone", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string Zone; //Field offset: 0x110
	[JsonProperty("eninv", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _enemyInvisible; //Field offset: 0x118
	[JsonProperty(PropertyName = "isClanWarChallange", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _clanWarChallange; //Field offset: 0x120
	[JsonProperty(PropertyName = "isbrawl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal Nullable<Boolean> IsBrawl; //Field offset: 0x128
	[JsonProperty(PropertyName = "cmpt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _isCompetition; //Field offset: 0x12C
	[JsonProperty(PropertyName = "istournament", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal Nullable<Boolean> IsTournament; //Field offset: 0x134
	[JsonProperty(PropertyName = "isrun", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal Nullable<Boolean> IsRun; //Field offset: 0x136
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty(PropertyName = "ppot", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅三东且东且上丟上 PixelPassTaskOpenType; //Field offset: 0x138
	[JsonProperty(PropertyName = "tasktype", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 上万丟丟万七丆七上 GameTaskType; //Field offset: 0x13C
	[JsonProperty(PropertyName = "clanchesttype", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string ClanChestType; //Field offset: 0x140
	[JsonProperty(PropertyName = "mobrole", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	[丘不丁丐丟一丑丐七(-1)]
	internal 丁丕三丟业丟七专不 MobRole; //Field offset: 0x148
	[JsonProperty(PropertyName = "isclangadget", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _isClanGadget; //Field offset: 0x150
	[JsonProperty(PropertyName = "isclanweapon", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _isClanWeapon; //Field offset: 0x158
	[JsonProperty(PropertyName = "tag", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string CompoundTag; //Field offset: 0x160
	[DefaultValue(丈七与与且丘专下业::None (0))]
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty(PropertyName = "ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丈七与与且丘专下业 TrainingStage; //Field offset: 0x168
	[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
	[JsonProperty("insquad", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _inSquad; //Field offset: 0x16C
	[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
	[JsonProperty("squadcount", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 squadCount; //Field offset: 0x174
	[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
	[JsonProperty("distance", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 distance; //Field offset: 0x17C
	[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
	[JsonProperty("health", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 health; //Field offset: 0x184
	[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
	[JsonProperty("armor", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丁丕三丟业丟七专不 armor; //Field offset: 0x18C
	[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
	[JsonProperty("incar", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _inCar; //Field offset: 0x194
	[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
	[JsonProperty("enemyincar", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _enemyinCar; //Field offset: 0x19C
	[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
	[JsonProperty("revenge", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _revenge; //Field offset: 0x1A4
	[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
	[JsonProperty("pickuphealth", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _pickupHealth; //Field offset: 0x1AC
	[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
	[JsonProperty("pickupammo", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _pickupAmmo; //Field offset: 0x1B4
	[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
	[JsonProperty("pickuparmor", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _pickupArmor; //Field offset: 0x1BC
	[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
	[JsonProperty("pickupsecret", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _pickupSecret; //Field offset: 0x1C4
	[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
	[JsonProperty("usinggadget", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	private 丁丕三丟业丟七专不 _usingGadget; //Field offset: 0x1CC
	[DefaultValue(丅丒东东丌丏七丏丌::All (7))]
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty(PropertyName = "healreason", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丒东东丌丏七丏丌 HealReason; //Field offset: 0x1D4
	[JsonProperty(PropertyName = "promtype", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丞不上七万丂不丞上 PromotionType; //Field offset: 0x1D8
	[JsonProperty(PropertyName = "getype", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal GameEventType GameEventType; //Field offset: 0x1DC
	[JsonProperty(PropertyName = "zonetags", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<String> ZoneTags; //Field offset: 0x1E0
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty(PropertyName = "tt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丞不不丆丘丄丘丛万 TransportType; //Field offset: 0x1E8
	[DefaultValue(BannerWindowType::None (99999))]
	[JsonProperty(PropertyName = "bwt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal BannerWindowType BannerWindowType; //Field offset: 0x1EC
	[JsonProperty(PropertyName = "tutid", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丞丗不丘世世丑与丙 TutorialId; //Field offset: 0x1F0

	internal bool EnemyInCar
	{
		internal get { } //Length: 88
		internal set { } //Length: 145
	}

	[JsonIgnore]
	internal bool EnemyInvisible
	{
		internal get { } //Length: 88
		internal set { } //Length: 102
	}

	[JsonIgnore]
	internal bool InARow
	{
		internal get { } //Length: 88
		internal set { } //Length: 102
	}

	internal bool InCar
	{
		internal get { } //Length: 88
		internal set { } //Length: 145
	}

	[JsonIgnore]
	internal bool InParty
	{
		internal get { } //Length: 85
		internal set { } //Length: 99
	}

	internal bool InSquad
	{
		internal get { } //Length: 88
		internal set { } //Length: 145
	}

	[JsonIgnore]
	internal bool IsClanGadget
	{
		internal get { } //Length: 88
		internal set { } //Length: 145
	}

	[JsonIgnore]
	internal bool IsClanWarChallange
	{
		internal get { } //Length: 88
		internal set { } //Length: 102
	}

	[JsonIgnore]
	internal bool IsClanWeapon
	{
		internal get { } //Length: 88
		internal set { } //Length: 145
	}

	[JsonIgnore]
	internal bool IsCompetition
	{
		internal get { } //Length: 88
		internal set { } //Length: 102
	}

	[JsonIgnore]
	internal bool IsNoArmor
	{
		internal get { } //Length: 88
		internal set { } //Length: 102
	}

	[JsonIgnore]
	internal bool IsSelfInvisible
	{
		internal get { } //Length: 88
		internal set { } //Length: 102
	}

	[JsonIgnore]
	internal bool IsZoomShot
	{
		internal get { } //Length: 88
		internal set { } //Length: 102
	}

	[JsonIgnore]
	internal bool KillInHead
	{
		internal get { } //Length: 88
		internal set { } //Length: 102
	}

	[JsonIgnore]
	internal bool NoDamage
	{
		internal get { } //Length: 88
		internal set { } //Length: 102
	}

	[JsonIgnore]
	internal bool NoDeath
	{
		internal get { } //Length: 88
		internal set { } //Length: 102
	}

	[JsonIgnore]
	internal bool NotTakingDamage
	{
		internal get { } //Length: 88
		internal set { } //Length: 102
	}

	[JsonIgnore]
	internal bool NotTakingZoneDamage
	{
		internal get { } //Length: 88
		internal set { } //Length: 102
	}

	[JsonIgnore]
	internal bool PerLife
	{
		internal get { } //Length: 85
		internal set { } //Length: 99
	}

	[JsonIgnore]
	internal bool PerMatch
	{
		internal get { } //Length: 85
		internal set { } //Length: 99
	}

	internal bool PickupAmmo
	{
		internal get { } //Length: 88
	}

	internal bool PickupArmor
	{
		internal get { } //Length: 88
	}

	internal bool PickupHealth
	{
		internal get { } //Length: 88
	}

	internal bool PickupSecret
	{
		internal get { } //Length: 88
	}

	internal bool Revenge
	{
		internal get { } //Length: 88
		internal set { } //Length: 145
	}

	[JsonIgnore]
	internal bool ShouldWin
	{
		internal get { } //Length: 88
		internal set { } //Length: 102
	}

	internal bool UsingGadget
	{
		internal get { } //Length: 88
	}

	public GameTaskActionSettings() { }

	internal bool get_EnemyInCar() { }

	internal bool get_EnemyInvisible() { }

	internal bool get_InARow() { }

	internal bool get_InCar() { }

	internal bool get_InParty() { }

	internal bool get_InSquad() { }

	internal bool get_IsClanGadget() { }

	internal bool get_IsClanWarChallange() { }

	internal bool get_IsClanWeapon() { }

	internal bool get_IsCompetition() { }

	internal bool get_IsNoArmor() { }

	internal bool get_IsSelfInvisible() { }

	internal bool get_IsZoomShot() { }

	internal bool get_KillInHead() { }

	internal bool get_NoDamage() { }

	internal bool get_NoDeath() { }

	internal bool get_NotTakingDamage() { }

	internal bool get_NotTakingZoneDamage() { }

	internal bool get_PerLife() { }

	internal bool get_PerMatch() { }

	internal bool get_PickupAmmo() { }

	internal bool get_PickupArmor() { }

	internal bool get_PickupHealth() { }

	internal bool get_PickupSecret() { }

	internal bool get_Revenge() { }

	internal bool get_ShouldWin() { }

	internal bool get_UsingGadget() { }

	internal void set_EnemyInCar(bool 丞丟丟上七丗不下丐) { }

	internal void set_EnemyInvisible(bool 丞丟丟上七丗不下丐) { }

	internal void set_InARow(bool 丞丟丟上七丗不下丐) { }

	internal void set_InCar(bool 丞丟丟上七丗不下丐) { }

	internal void set_InParty(bool 丞丟丟上七丗不下丐) { }

	internal void set_InSquad(bool 丞丟丟上七丗不下丐) { }

	internal void set_IsClanGadget(bool 丞丟丟上七丗不下丐) { }

	internal void set_IsClanWarChallange(bool 丞丟丟上七丗不下丐) { }

	internal void set_IsClanWeapon(bool 丞丟丟上七丗不下丐) { }

	internal void set_IsCompetition(bool 丞丟丟上七丗不下丐) { }

	internal void set_IsNoArmor(bool 丞丟丟上七丗不下丐) { }

	internal void set_IsSelfInvisible(bool 丞丟丟上七丗不下丐) { }

	internal void set_IsZoomShot(bool 丞丟丟上七丗不下丐) { }

	internal void set_KillInHead(bool 丞丟丟上七丗不下丐) { }

	internal void set_NoDamage(bool 丞丟丟上七丗不下丐) { }

	internal void set_NoDeath(bool 丞丟丟上七丗不下丐) { }

	internal void set_NotTakingDamage(bool 丞丟丟上七丗不下丐) { }

	internal void set_NotTakingZoneDamage(bool 丞丟丟上七丗不下丐) { }

	internal void set_PerLife(bool 丞丟丟上七丗不下丐) { }

	internal void set_PerMatch(bool 丞丟丟上七丗不下丐) { }

	internal void set_Revenge(bool 丞丟丟上七丗不下丐) { }

	internal void set_ShouldWin(bool 丞丟丟上七丗不下丐) { }

}
