//Type is in global namespace

internal class EventStoreBankViewActionSpecificElement : MonoBehaviour
{
	[SerializeField]
	internal List<OfferItemType> ForTypes; //Field offset: 0x20
	[SerializeField]
	internal string CustomType; //Field offset: 0x28
	[SerializeField]
	internal List<UILabel> CustomHeaderLabels; //Field offset: 0x30
	[SerializeField]
	internal UILabel DetailsCount; //Field offset: 0x38
	[SerializeField]
	internal List<UIWidget> DetailsWidgets; //Field offset: 0x40
	[SerializeField]
	internal UISprite SetSprite; //Field offset: 0x48

	public EventStoreBankViewActionSpecificElement() { }

}
