namespace Rilisoft;

public abstract class BaseOfferItemCellView : MonoBehaviour
{
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private OfferItem _item; //Field offset: 0x20
	private Action<BaseOfferItemCellView> 丙与不丕丒丈丛丁丝; //Field offset: 0x28
	[CompilerGenerated]
	private bool <丘与丈丈丁丂丟丐丝>k__BackingField; //Field offset: 0x30

	public bool 丆与且与丌丕专丐丆
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected abstract ButtonHandler 三一丑丗丁丞丞丛丐
	{
		 get { } //Length: 0
	}

	public OfferItem 世丄丞万上丞丞丄丆
	{
		 get { } //Length: 5
	}

	protected BaseOfferItemCellView() { }

	protected override void Awake() { }

	[CompilerGenerated]
	public bool get_IsSelected() { }

	public OfferItem get_Item() { }

	private void OnClick() { }

	public override void Set(OfferItem 万丙且丕丑丛丕下下, Action<BaseOfferItemCellView> 丈上丌不丑且上丞丗) { }

	public override void SetSelected(bool 丅丌丌丈万业丆且七) { }

	protected override void Update() { }

	private void 不丆专丘丗且丒一丅(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	[CompilerGenerated]
	protected void 丐世专丌丈丒丒一丕(bool 丞丟丙丅下万丒丙七) { }

	protected abstract ButtonHandler 东丒东三丐世丙丌且() { }

}
