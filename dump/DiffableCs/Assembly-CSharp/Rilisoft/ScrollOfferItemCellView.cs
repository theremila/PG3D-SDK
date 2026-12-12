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

	protected virtual ButtonHandler 三一丑丗丁丞丞丛丐
	{
		 get { } //Length: 171
	}

	private UIBasicSprite 丌丕丅丄且丙下且一
	{
		private get { } //Length: 107
	}

	public ScrollOfferItemCellView() { }

	public virtual void Set(OfferItem 万丙且丕丑丛丕下下, Action<BaseOfferItemCellView> 丈上丌不丑且上丞丗) { }

	public virtual void SetSelected(bool 丅丌丌丈万业丆且七) { }

	private UIBasicSprite 丑丁丒专且丐丐三专() { }

	protected virtual ButtonHandler 东丒东三丐世丙丌且() { }

}
