namespace Rilisoft;

public abstract class BaseOfferItemCellView : MonoBehaviour
{
	[SerializeField]
	[七世与丄专丌丁七东]
	private OfferItem _item; //Field offset: 0x20
	private Action<BaseOfferItemCellView> 丛丛丗世丐万丐且三; //Field offset: 0x28
	[CompilerGenerated]
	private bool <上丗专丘一丒丙不丘>k__BackingField; //Field offset: 0x30

	public bool 一与丏丄丕丆丂丛且
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected abstract ButtonHandler 万丞丐丕丑三丙丈丌
	{
		 get { } //Length: 0
	}

	public OfferItem 丗丕一且丕丂一专丟
	{
		 get { } //Length: 5
	}

	protected BaseOfferItemCellView() { }

	protected override void Awake() { }

	[CompilerGenerated]
	public bool get_IsSelected() { }

	public OfferItem get_Item() { }

	private void OnClick() { }

	public override void Set(OfferItem 世丅丐丆丘业丂丒丂, Action<BaseOfferItemCellView> 丆一丗丏与上丐业一) { }

	public override void SetSelected(bool 丄且丝丘丑丏丝丈丅) { }

	protected override void Update() { }

	[CompilerGenerated]
	protected void 上万丅专丙丙丞丅丘(bool 丞丟丟上七丗不下丐) { }

	protected abstract ButtonHandler 世万上丞丒丘丅丒专() { }

	private void 东专丁丕丏上丏丞下(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

}
