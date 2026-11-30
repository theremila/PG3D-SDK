//Type is in global namespace

public sealed class PropertiesArmoryItemContainer : MonoBehaviour
{
	[SerializeField]
	internal GameObject AssetBundlesDownloadingContainer; //Field offset: 0x20
	[SerializeField]
	internal AssetBundlesStateMonitorView AssetBundlesStateMonitorView; //Field offset: 0x28
	[SerializeField]
	private UIButton propertiesPopupButton; //Field offset: 0x30
	[SerializeField]
	private UIButton propertiesPopupMeleeButton; //Field offset: 0x38
	[SerializeField]
	private UIButton propertiesPopupCraftButton; //Field offset: 0x40
	[SerializeField]
	private UIButton freeUpgradeButton; //Field offset: 0x48
	[SerializeField]
	private FreeUpCategoryGuiNotification freeUpGuiNotification; //Field offset: 0x50
	[SerializeField]
	private PropertiesPopupController propertiesPopupController; //Field offset: 0x58
	[SerializeField]
	private List<FreeUpCategoryGuiNotification> freeUpUpgradeButtonIndicators; //Field offset: 0x60
	public GameObject petsAndEggsEmptyProperties; //Field offset: 0x68
	public UILabel eggNameLabel; //Field offset: 0x70
	public GameObject hatchingOtherEgg; //Field offset: 0x78
	public SpeedupEggButton speedupEggForGold; //Field offset: 0x80
	public UILabel hatchEggTimeLabel; //Field offset: 0x88
	public UILabel speedupEggTimeAdvertiesementRewards; //Field offset: 0x90
	public UILabel instantHatchEggPrice; //Field offset: 0x98
	public GameObject eggHatchButton; //Field offset: 0xA0
	public GameObject eggInstantButton; //Field offset: 0xA8
	public GameObject eggSpeedupButton; //Field offset: 0xB0
	public GameObject eggSpeedupAdButton; //Field offset: 0xB8
	public GameObject boughtArmorClosedByDivision; //Field offset: 0xC0
	public UILabel boughtArmorClosedByDivisionLabel; //Field offset: 0xC8
	public UISprite boughtArmorClosedByDivisionShield; //Field offset: 0xD0
	public UILabel emptyPropertiesDescriptionLabel; //Field offset: 0xD8
	public GameObject infoScreenDivisionShieldContainer; //Field offset: 0xE0
	public UISprite infoScreenDivisionShield; //Field offset: 0xE8
	public GameObject closedByDivisionGunProperties; //Field offset: 0xF0
	public UILabel closedByDivisionGunPropertiesLabel; //Field offset: 0xF8
	public UILabel closedByDivisionGunPropertiesHeader; //Field offset: 0x100
	public UIButton goToClans; //Field offset: 0x108
	public GameObject goToClansDisabled; //Field offset: 0x110
	public UILabel goToClansLevelRequired; //Field offset: 0x118
	public GameObject goToClansGetParts; //Field offset: 0x120
	public UpgradeWeaponButton maxUpgradeWeaponBtn; //Field offset: 0x128
	public UpgradeWeaponButton oneUpgradeWeaponBtn; //Field offset: 0x130
	public UpgradeWeaponButton rarityUpgradeWeaponBtn; //Field offset: 0x138
	public GameObject offlineUpgradeBtn; //Field offset: 0x140
	public EfficiencyBar efficiencyWeaponBar; //Field offset: 0x148
	public GameObject maxUpgradeWeaponGoToTraiderBtn; //Field offset: 0x150
	public UILabel maxUpgradeWeaponGoToTraiderDays; //Field offset: 0x158
	public GameObject rarityUpgradeWeaponGoToTraiderBtn; //Field offset: 0x160
	public UILabel rarityUpgradeWeaponGoToTraiderDays; //Field offset: 0x168
	public GameObject weaponBackground; //Field offset: 0x170
	public GameObject background; //Field offset: 0x178
	public GameObject shopRightContainer; //Field offset: 0x180
	public GameObject shopProperties; //Field offset: 0x188
	public LoopCustomUiSetter loopUiSetter; //Field offset: 0x190
	public LoopCustomUiSetter loopUiBgSetter; //Field offset: 0x198
	public GameObject settingPlashka; //Field offset: 0x1A0
	public GameObject targetActionTimerContainer; //Field offset: 0x1A8
	public UILabel targetActionTimer; //Field offset: 0x1B0
	public GameObject tournamentProPlashka; //Field offset: 0x1B8
	public UILabel battleRoyaleDescription; //Field offset: 0x1C0
	public GameObject LevelRequirdForGrayedItems; //Field offset: 0x1C8
	public UILabel LevelRequirdForGrayedItemsLabels; //Field offset: 0x1D0
	public UIButton discountButtonTargetActions; //Field offset: 0x1D8
	public GameObject goToCraftEventSectionButton; //Field offset: 0x1E0
	public GameObject winSetButton; //Field offset: 0x1E8
	[Header("Navigation Buttons")]
	public GameObject goToTraderButton; //Field offset: 0x1F0
	public GameObject goToEventRouletButton; //Field offset: 0x1F8
	public UIButton goToTournamentButton; //Field offset: 0x200
	public GameObject goToGatchaButton; //Field offset: 0x208
	public GameObject goToChestsEventButton; //Field offset: 0x210
	public GameObject goToContestButton; //Field offset: 0x218
	public UIButton freeBattlePassButton; //Field offset: 0x220
	public UIButton paidBattlePassButton; //Field offset: 0x228
	[Space(10)]
	public GameObject setTip; //Field offset: 0x230
	public UILabel craftSetName; //Field offset: 0x238
	public UILabel craftSetDescription; //Field offset: 0x240
	public UILabel craftAvatarName; //Field offset: 0x248
	public GameObject categoryBackground; //Field offset: 0x250
	public UILabel categoryLabel; //Field offset: 0x258
	public List<UILabel> noviceArmorMatchesLeft; //Field offset: 0x260
	public GameObject eventStoreUniquePlashka; //Field offset: 0x268
	public GameObject eventStoreTimerContainer; //Field offset: 0x270
	public UILabel eventStoreTimer; //Field offset: 0x278
	public GameObject eventStoreBackground; //Field offset: 0x280
	public GameObject[] craftEventAvatarItemContainers; //Field offset: 0x288
	public UILabel[] craftEventAvatarItemNames; //Field offset: 0x290
	public UILabel[] craftEventAvatarItemProperties; //Field offset: 0x298
	public GameObject craftSetsProperties; //Field offset: 0x2A0
	public GameObject craftEventAvatarProperties; //Field offset: 0x2A8
	public GameObject buyDetailsButton; //Field offset: 0x2B0
	public GameObject itemIsCrafted; //Field offset: 0x2B8
	public UILabel gunInRentLabel; //Field offset: 0x2C0
	public UILabel armorDurability; //Field offset: 0x2C8
	public SpeedUpButtonControl speedupCraft; //Field offset: 0x2D0
	public SpeedUpButtonControl speedupArmor; //Field offset: 0x2D8
	public bool disableAnimations; //Field offset: 0x2E0
	public GameObject freeUp; //Field offset: 0x2E8
	public GameObject freeUpWeapon; //Field offset: 0x2F0
	public GameObject gemPrice; //Field offset: 0x2F8
	public GameObject coinPrice; //Field offset: 0x300
	public UILabel priceLabel; //Field offset: 0x308
	public UIToggle skinsButton; //Field offset: 0x310
	public UISprite tierShieldSprite; //Field offset: 0x318
	public UILabel upgradingToLevel; //Field offset: 0x320
	public UILabel upgradingTimeRemains; //Field offset: 0x328
	public UIButton craftButton; //Field offset: 0x330
	public UIButton crateLootButton; //Field offset: 0x338
	public UIButton openCrateButton; //Field offset: 0x340
	public GameObject needTierPet; //Field offset: 0x348
	public UILabel needTierPetLabel; //Field offset: 0x350
	public GameObject needMoreTrophiesPanel; //Field offset: 0x358
	public GameObject renamePetButton; //Field offset: 0x360
	public UITable specialTable; //Field offset: 0x368
	public UITable gadgetPropertyTable; //Field offset: 0x370
	public UITable armorPropertyTable; //Field offset: 0x378
	public GameObject specialVehicleContainer; //Field offset: 0x380
	public SetHeadLabelText transportLevelLabel; //Field offset: 0x388
	public GameObject specialParamsBackground; //Field offset: 0x390
	public GameObject weaponProperties; //Field offset: 0x398
	public GameObject meleeProperties; //Field offset: 0x3A0
	public GameObject specialParams; //Field offset: 0x3A8
	public GameObject nonArmorWearProperties; //Field offset: 0x3B0
	public GameObject armorWearProperties; //Field offset: 0x3B8
	public GameObject skinProperties; //Field offset: 0x3C0
	public GameObject gadgetProperties; //Field offset: 0x3C8
	public GameObject leagueSkinProperties; //Field offset: 0x3D0
	public GameObject battleRoyaleProperties; //Field offset: 0x3D8
	public GameObject emptyWeaponProperties; //Field offset: 0x3E0
	public GameObject armorProperties; //Field offset: 0x3E8
	public GameObject miscProperties; //Field offset: 0x3F0
	public UILabel fireRate; //Field offset: 0x3F8
	public UILabel fireRateMElee; //Field offset: 0x400
	public UILabel mobility; //Field offset: 0x408
	public UILabel mobilityMelee; //Field offset: 0x410
	public UILabel capacity; //Field offset: 0x418
	public UILabel damage; //Field offset: 0x420
	public UILabel efficiencyDamage; //Field offset: 0x428
	public UILabel damageMelee; //Field offset: 0x430
	public UILabel damageInHead; //Field offset: 0x438
	public UILabel weaponsRarityLabel; //Field offset: 0x440
	public UILabel descriptionGadget; //Field offset: 0x448
	public List<UILabel> weaponEfficiency; //Field offset: 0x450
	public List<UILabel> weaponEfficiencyLabels; //Field offset: 0x458
	public List<GameObject> weaponEfficiencyArrowUp; //Field offset: 0x460
	public List<GameObject> weaponEfficiencyArrowDown; //Field offset: 0x468
	public List<UIWidget> weaponEfficiencyColorRessivers; //Field offset: 0x470
	public GameObject gadgetEfficiencyContainer; //Field offset: 0x478
	public List<UILabel> gadgetEfficiency; //Field offset: 0x480
	public GameObject armorEfficiencyContainer; //Field offset: 0x488
	public List<UILabel> armorEfficiency; //Field offset: 0x490
	public List<UILabel> armorEfficiencyLabels; //Field offset: 0x498
	public GameObject miniArmorInfoRarityContainer; //Field offset: 0x4A0
	public List<UILabel> miniArmorInfoRarity; //Field offset: 0x4A8
	public GameObject miniMiscInfoRarityContainer; //Field offset: 0x4B0
	public List<UILabel> miniMiscInfoRarity; //Field offset: 0x4B8
	public GameObject miniGadgetInfoRarityContainer; //Field offset: 0x4C0
	public List<UILabel> miniGadgetInfoRarity; //Field offset: 0x4C8
	public List<UILabel> miniWeaponInfoRarity; //Field offset: 0x4D0
	public List<UILabel> energy; //Field offset: 0x4D8
	public List<UILabel> energyCount; //Field offset: 0x4E0
	public UILabel[] efficiencyDamageFormatted; //Field offset: 0x4E8
	public UIButton upgradeButton; //Field offset: 0x4F0
	public UIButton speedUpButton; //Field offset: 0x4F8
	public UIButton trainButton; //Field offset: 0x500
	public UIButton buyButton; //Field offset: 0x508
	public UIButton equipButton; //Field offset: 0x510
	public UIButton unequipButton; //Field offset: 0x518
	public UIButton infoButton; //Field offset: 0x520
	public UIButton editButton; //Field offset: 0x528
	public UIButton deleteButton; //Field offset: 0x530
	public UIButton enableButton; //Field offset: 0x538
	public UIButton createButton; //Field offset: 0x540
	public UIButton tryGun; //Field offset: 0x548
	public UIButton watchAdvertisement; //Field offset: 0x550
	public GameObject equipDisabledButton; //Field offset: 0x558
	public UIButton toWeapon; //Field offset: 0x560
	public GameObject weaponWillBeAvailableSoon; //Field offset: 0x568
	public UIButton buyWeaponSkin; //Field offset: 0x570
	public UIButton getWeaponSkin; //Field offset: 0x578
	public GameObject weaponSkinWillBeAvailableSoon; //Field offset: 0x580
	public List<UILabel> upgradeButtonLabels; //Field offset: 0x588
	public List<UILabel> upgradeButtonLabelsCenter; //Field offset: 0x590
	public SetHeadLabelText speedUpToLevelLabel; //Field offset: 0x598
	public UILabel upgradeToLevelLabel; //Field offset: 0x5A0
	public Transform upgradeLabel; //Field offset: 0x5A8
	public GameObject equipped; //Field offset: 0x5B0
	public GameObject needTier; //Field offset: 0x5B8
	public UILabel needTierLabel; //Field offset: 0x5C0
	public List<UILabel> needTierLabelAdditional; //Field offset: 0x5C8
	public GameObject needTierWeapon; //Field offset: 0x5D0
	public UILabel needTierWeaponLabel; //Field offset: 0x5D8
	public GameObject needBuyPrevious; //Field offset: 0x5E0
	public UILabel needBuyPreviousLabel; //Field offset: 0x5E8
	public List<UISprite> effectsSprites; //Field offset: 0x5F0
	public List<UILabel> effectsLabels; //Field offset: 0x5F8
	public List<UILabel> armorEffectDescriptionLabel; //Field offset: 0x600
	public List<UILabel> miscDescriptionLabel; //Field offset: 0x608
	public UILabel maxLevelLabel; //Field offset: 0x610
	public List<GadgetPropertyItem> gadgetsPropertiesList; //Field offset: 0x618
	public List<GadgetPropertyItem> armorPropertiesList; //Field offset: 0x620
	public UILabel nonArmorWearDEscription; //Field offset: 0x628
	public UILabel armorWearDescription; //Field offset: 0x630
	public UILabel armorCountLabel; //Field offset: 0x638
	public UILabel gadgetNameLabel; //Field offset: 0x640
	public UILabel armorName; //Field offset: 0x648
	public GameObject tryGunPanel; //Field offset: 0x650
	public UILabel tryGunMatchesCount; //Field offset: 0x658
	public UILabel tryGunDiscountTime; //Field offset: 0x660
	public PriceContainer price; //Field offset: 0x668
	public PriceLabel priceUp; //Field offset: 0x670
	public List<UILabel> weaponCurrentLevel; //Field offset: 0x678
	public GameObject damageUpForSettingsLabel; //Field offset: 0x680
	public GameObject damageUpForSettingsBackground; //Field offset: 0x688
	public GameObject superUpDiscount; //Field offset: 0x690
	public GameObject discountPanel; //Field offset: 0x698
	public UILabel discountLabel; //Field offset: 0x6A0
	public float MaxDPS; //Field offset: 0x6A8
	public float MinDPS; //Field offset: 0x6AC
	public float MaxDPSPrevTier; //Field offset: 0x6B0
	public float MinDPSPrevTier; //Field offset: 0x6B4
	public float CurDPS; //Field offset: 0x6B8
	public float NextDPS; //Field offset: 0x6BC
	public float SettingsDPS; //Field offset: 0x6C0
	internal ItemRarity 丟不世丕丗七丟丘丕; //Field offset: 0x6C4
	public bool isItemCurrentTier; //Field offset: 0x6C8
	public PriceContainer armoryPrice; //Field offset: 0x6D0
	public UILabel descriptionText; //Field offset: 0x6D8
	public GameObject addDPSContainer; //Field offset: 0x6E0
	public UILabel addDpsLabel; //Field offset: 0x6E8
	public GameObject combatLevelGO; //Field offset: 0x6F0
	public UILabel[] combatLevelLabel; //Field offset: 0x6F8
	public UISprite rightButtonBlockSprite; //Field offset: 0x700
	public GameObject offlineIndicator; //Field offset: 0x708
	public UILabel upgradeButtonBlockedLable; //Field offset: 0x710
	public bool isSimplySkinMode; //Field offset: 0x718
	public GameObject skinNameContainer; //Field offset: 0x720
	public UILabel skinNameText; //Field offset: 0x728
	public GameObject skinDescriptionContainer; //Field offset: 0x730

	internal FreeUpCategoryGuiNotification 万丝丟七上上丅丅丌
	{
		internal get { } //Length: 5
	}

	internal List<FreeUpCategoryGuiNotification> 丌丏丙丘丑专下丐下
	{
		internal get { } //Length: 5
	}

	internal PropertiesPopupController 与且丕业丛丕丏三丈
	{
		internal get { } //Length: 5
	}

	internal UIButton 丏丆丛丄丕下专三业
	{
		internal get { } //Length: 5
	}

	internal UIButton 丗七丆业丞三与丛三
	{
		internal get { } //Length: 5
	}

	internal UIButton 世丂丅世丛丟一丞七
	{
		internal get { } //Length: 5
	}

	internal UIButton 丙丌丙丅专丌万不下
	{
		internal get { } //Length: 5
	}

	public PropertiesArmoryItemContainer() { }

	public void ToggleRightInfo(bool 且三丆丈丙丏东丏业) { }

	internal FreeUpCategoryGuiNotification 万专丟丙且且丌七丒() { }

	internal List<FreeUpCategoryGuiNotification> 丈上丄七丙丂丒丟丝() { }

	internal UIButton 下七丌三万丐丏丟世() { }

	internal UIButton 丑丆丂下丁丗且世下() { }

	internal UIButton 世上世丙丐丗下专丅() { }

	internal UIButton 丛丗业七上业业丛不() { }

	internal PropertiesPopupController 丛丛丁丑丅业丂丝丝() { }

}
