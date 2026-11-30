//Type is in global namespace

internal sealed class MailBoxChildFullContet : PGBehaviour
{
	[Header("Set true if have picture.")]
	[SerializeField]
	internal bool isPicture; //Field offset: 0x50
	[SerializeField]
	internal GameObject MailBoxCompleteSubcribeButton; //Field offset: 0x58
	[SerializeField]
	internal UILabel MailBoxCompleteSubcribeButtonText; //Field offset: 0x60
	[SerializeField]
	internal GameObject MailBoxPromocode; //Field offset: 0x68
	[SerializeField]
	internal UILabel MailBoxPromocodeText; //Field offset: 0x70
	[SerializeField]
	internal GameObject MailBoxAllButtons; //Field offset: 0x78
	[SerializeField]
	internal GameObject MailBoxAllButtonsDetailButton; //Field offset: 0x80
	[SerializeField]
	internal UIGrid MailBoxGridAllButtons; //Field offset: 0x88
	[SerializeField]
	internal GameObject MailBoxUrlSingle; //Field offset: 0x90
	[SerializeField]
	internal GameObject MailBoxShop; //Field offset: 0x98
	[SerializeField]
	internal MailBoxSubcribeButton MailBoxSubcribeButton; //Field offset: 0xA0
	[SerializeField]
	internal GameObject GetAllRewardButton; //Field offset: 0xA8
	[SerializeField]
	internal UILabel MailBoxUrlSingleLabel; //Field offset: 0xB0
	[SerializeField]
	internal UILabel MailBoxDetailButtonLabel; //Field offset: 0xB8
	[SerializeField]
	internal UILabel descOrMessageLabel; //Field offset: 0xC0
	[Header("Reward Settings")]
	[SerializeField]
	internal GameObject MessageRewardContainer; //Field offset: 0xC8
	[SerializeField]
	internal SmartUiGrid rewardGrid; //Field offset: 0xD0
	[SerializeField]
	internal SmartUiGrid rewardCurrencyGrid; //Field offset: 0xD8
	[Header("Кнопки перехода в магазин")]
	[SerializeField]
	internal GameObject OpenGoogleStoreButton; //Field offset: 0xE0
	[SerializeField]
	internal GameObject OpenAppleStoreButton; //Field offset: 0xE8
	[SerializeField]
	internal GameObject OpenAmazonStoreButton; //Field offset: 0xF0
	[SerializeField]
	internal GameObject OpenHuaweiStoreButton; //Field offset: 0xF8
	[SerializeField]
	internal GameObject OpenOneStoreStoreButton; //Field offset: 0x100

	public MailBoxChildFullContet() { }

}
