namespace Rilisoft;

public class ScrollOfferItemCellView : BaseOfferItemCellView
{
	[SerializeField]
	private UILabel _nameLabel; //Field offset: 0x38
	[SerializeField]
	private UILabel _partsCountLabel; //Field offset: 0x40
	[SerializeField]
	private GameObject _partsIndicator; //Field offset: 0x48
	[SerializeField]
	private GameObject[] _showIfSelected; //Field offset: 0x50
	[SerializeField]
	private UIBasicSprite _texture; //Field offset: 0x58

	protected virtual ButtonHandler 万丞丐丕丑三丙丈丌
	{
		 get { } //Length: 171
	}

	private UIBasicSprite 世丟东丗三丐丄三丛
	{
		private get { } //Length: 107
	}

	public ScrollOfferItemCellView() { }

	public virtual void Set(OfferItem 世丅丐丆丘业丂丒丂, Action<BaseOfferItemCellView> 丆一丗丏与上丐业一) { }

	public virtual void SetSelected(bool 丄且丝丘丑丏丝丈丅) { }

	private UIBasicSprite 上丁丝三丗且三下上() { }

	protected virtual ButtonHandler 世万上丞丒丘丅丒专() { }

}
