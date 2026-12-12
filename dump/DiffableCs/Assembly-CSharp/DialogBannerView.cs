//Type is in global namespace

internal sealed class DialogBannerView : PGBehaviour
{
	[SerializeField]
	private SimpleBunner simpleBunner; //Field offset: 0x50
	[SerializeField]
	private List<UILabel> headerLabel; //Field offset: 0x58
	[SerializeField]
	private List<UILabel> messageLabel_1; //Field offset: 0x60
	[SerializeField]
	private List<UILabel> messageLabel_2; //Field offset: 0x68
	[SerializeField]
	private List<UILabel> okButtonLabel; //Field offset: 0x70
	[SerializeField]
	private List<UILabel> cancelButtonLabel; //Field offset: 0x78
	[SerializeField]
	private List<GameObject> okButton; //Field offset: 0x80
	[SerializeField]
	private List<GameObject> cancelButton; //Field offset: 0x88
	[SerializeField]
	private List<UIRect> rectsToUpdate; //Field offset: 0x90
	[SerializeField]
	private List<WidgetLayout> layouts; //Field offset: 0x98
	[SerializeField]
	private List<ViewGroup> viewGroups; //Field offset: 0xA0
	private DialogBannerViewData 丛丐丐业丝丑丘丌丆; //Field offset: 0xA8

	public DialogBannerView() { }

	public void Hide() { }

	public void Show(DialogBannerViewData 下丌丆丟七丏万丙丁) { }

	public void U_Cancel() { }

	public void U_Ok() { }

}
