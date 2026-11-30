//Type is in global namespace

internal class DialogBannerViewData
{
	[SerializeField]
	internal bool localizationKeys; //Field offset: 0x10
	[SerializeField]
	internal string viewGroupName; //Field offset: 0x18
	[SerializeField]
	internal string headerText; //Field offset: 0x20
	[SerializeField]
	internal string messageText_1; //Field offset: 0x28
	[SerializeField]
	internal string messageText_2; //Field offset: 0x30
	[SerializeField]
	internal bool showOkButton; //Field offset: 0x38
	[SerializeField]
	internal string okButtonText; //Field offset: 0x40
	[SerializeField]
	internal Action onOk; //Field offset: 0x48
	[SerializeField]
	internal bool showCancelButton; //Field offset: 0x50
	[SerializeField]
	internal string cancelButtonText; //Field offset: 0x58
	[SerializeField]
	internal Action onCancel; //Field offset: 0x60

	public DialogBannerViewData() { }

}
