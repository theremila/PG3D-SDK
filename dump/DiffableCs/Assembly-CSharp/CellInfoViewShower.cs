//Type is in global namespace

internal sealed class CellInfoViewShower : PGBehaviour
{
	[SerializeField]
	private PromotionCellView cellView; //Field offset: 0x50
	[SerializeField]
	private CellInfoView cellInfoView; //Field offset: 0x58
	[SerializeField]
	private Transform itemViewerHolder; //Field offset: 0x60

	public CellInfoViewShower() { }

	public void OnClick() { }

}
