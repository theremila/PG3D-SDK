namespace PGCompany;

public class UIKitPriceBadgeApplier : MonoBehaviour
{
	public UIWidget root; //Field offset: 0x20
	public UIWidget icon; //Field offset: 0x28
	public UILabel value; //Field offset: 0x30
	public WidgetLayout layout; //Field offset: 0x38
	public UIKitPriceBadgeSettings[] sizes; //Field offset: 0x40
	public UIKitPriceBadgeSettings settings; //Field offset: 0x48
	public bool enough; //Field offset: 0x50
	public Color normalColor; //Field offset: 0x54
	public Color notEnoughColor; //Field offset: 0x64

	public UIKitPriceBadgeApplier() { }

	public void Apply(UIKitPriceBadgeSettings 丆专丆七丛丁丆万丂) { }

	private void OnEnable() { }

	public void SetEnough(bool 丙丅丂上丙丐丑业丂) { }

	public void SetPrice(int 丑与世丈专不丕丛丞, bool 丙丅丂上丙丐丑业丂) { }

	public void SetSize(int 丏丛七专三丕丆世一) { }

}
