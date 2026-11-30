//Type is in global namespace

public class InappRememberedBonus
{
	internal class EventCurrency
	{
		public int Count; //Field offset: 0x10
		public string EventId; //Field offset: 0x18

		public EventCurrency() { }

	}

	public string TransactionId; //Field offset: 0x10
	public string Action; //Field offset: 0x18
	public int Multiplier; //Field offset: 0x20
	public string ActionStartTime; //Field offset: 0x28
	public int ArmorUpgrade; //Field offset: 0x30
	public string ArmorId; //Field offset: 0x38
	public int BattlePassCurrency; //Field offset: 0x40
	public string OfferId; //Field offset: 0x48
	public TierContextType OfferContextType; //Field offset: 0x50
	public OfferModule OfferModule; //Field offset: 0x54
	public AdaptiveModuleType OfferSubModule; //Field offset: 0x58
	public int ClanChestId; //Field offset: 0x5C
	public int ClanCurrency; //Field offset: 0x60
	public int ClanSeason; //Field offset: 0x64
	public int Coins; //Field offset: 0x68
	public int Count; //Field offset: 0x6C
	public string CurrencyLeprechaun; //Field offset: 0x70
	public int DaysLeprechaun; //Field offset: 0x78
	public int DetailsCount; //Field offset: 0x7C
	public string DetailsItemId; //Field offset: 0x80
	public List<EventCurrency> EventCurrencies; //Field offset: 0x88
	public int FortItemDetails; //Field offset: 0x90
	public string FortItemDetailsTag; //Field offset: 0x98
	public bool FromBattlePass; //Field offset: 0xA0
	public int GachaFreeSpins; //Field offset: 0xA4
	public List<String> GadgetIds; //Field offset: 0xA8
	public int Gems; //Field offset: 0xB0
	public string GroupActionUniqueKey; //Field offset: 0xB8
	public int GroupIndex; //Field offset: 0xC0
	public string InappId; //Field offset: 0xC8
	public bool IsEventCurrencyBonus; //Field offset: 0xD0
	public bool IsVipBonus; //Field offset: 0xD1
	public bool IsPetCardsDirect; //Field offset: 0xD2
	public List<String> LobbyItemsIds; //Field offset: 0xD8
	public int PerDayLeprechaun; //Field offset: 0xE0
	public string PetId; //Field offset: 0xE8
	public List<String> PetsIds; //Field offset: 0xF0
	public int Quantity; //Field offset: 0xF8
	public int RoyaleDetails; //Field offset: 0xFC
	public string RoyaleDetailsTag; //Field offset: 0x100
	public List<String> RoyaleIds; //Field offset: 0x108
	public int SubGroupIndex; //Field offset: 0x110
	public int VipSeconds; //Field offset: 0x114
	public int WeaponDetails; //Field offset: 0x118
	public string WeaponDetailsWeaponTag; //Field offset: 0x120
	public string WeaponId; //Field offset: 0x128
	public List<String> WeaponsIds; //Field offset: 0x130
	public string WeaponUpgrade; //Field offset: 0x138
	public string WeaponLevelUpgrade; //Field offset: 0x140
	public string WeaponQualityUpgrade; //Field offset: 0x148
	public List<String> WearIds; //Field offset: 0x150
	public List<String> OfferItems; //Field offset: 0x158
	public List<String> OfferItemsInfo; //Field offset: 0x160
	public bool IsCraftCurrency; //Field offset: 0x168
	public bool IsModuleChest; //Field offset: 0x169
	public int Character; //Field offset: 0x16C
	public string Promotion; //Field offset: 0x170
	public string DeserializedPromotion; //Field offset: 0x178
	public string PromotionId; //Field offset: 0x180
	public List<String> ItemParams; //Field offset: 0x188
	public List<String> ItemsParamsForAnalytics; //Field offset: 0x190
	public string Gifts; //Field offset: 0x198
	public int Real; //Field offset: 0x1A0
	public bool IsClanSilver; //Field offset: 0x1A4
	public long ServerTime; //Field offset: 0x1A8
	public bool IsClanGift; //Field offset: 0x1B0
	public bool IsFriendGift; //Field offset: 0x1B1
	public int AddCurrencyCause; //Field offset: 0x1B4
	public string BonusKey; //Field offset: 0x1B8
	public int ObtainWeaponCause; //Field offset: 0x1C0
	public int ObtainSourceType; //Field offset: 0x1C4
	public string ObtainSourceId; //Field offset: 0x1C8
	public bool IsUniversalPromotionGift; //Field offset: 0x1D0
	public int PixelPassPremium; //Field offset: 0x1D4
	public string StringParams1; //Field offset: 0x1D8
	private 丌与丁丆丞丂下一丙 _storePromotion; //Field offset: 0x1E0
	private 三丙东丛丐丁世丒万 _promotionIdentificator; //Field offset: 0x1E8
	public string BuyerId; //Field offset: 0x1F0

	internal 三丙东丛丐丁世丒万 PromotionIdentificator
	{
		internal get { } //Length: 147
	}

	internal 丌与丁丆丞丂下一丙 StorePromotion
	{
		internal get { } //Length: 341
	}

	public InappRememberedBonus() { }

	internal 三丙东丛丐丁世丒万 get_PromotionIdentificator() { }

	internal 丌与丁丆丞丂下一丙 get_StorePromotion() { }

	public virtual string ToString() { }

	internal static List<OfferItem> 丝丙丈丄世丅丄且丑(InappRememberedBonus 丈丏丁万世与上丁丁) { }

}
