namespace PGCompany;

internal sealed class UIScrollViewStepButton : MonoBehaviour
{
	[SerializeField]
	private UIScrollView _scrollView; //Field offset: 0x20
	[SerializeField]
	private int _direction; //Field offset: 0x28
	[SerializeField]
	private float _pageFraction; //Field offset: 0x2C
	[SerializeField]
	private float _springStrength; //Field offset: 0x30

	public UIScrollViewStepButton() { }

	private void OnClick() { }

}
