//Type is in global namespace

public class FortFieldUICell : MonoBehaviour
{
	[SerializeField]
	private SquareFieldCellSize _cellSize; //Field offset: 0x20
	[SerializeField]
	private PlaceableItemSettings itemSettings; //Field offset: 0x28

	public FortFieldUICell() { }

	private void OnClick() { }

}
