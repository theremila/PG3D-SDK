namespace PGCompany;

public class UIKitButtonSizeApplier : MonoBehaviour
{
	public UIWidget root; //Field offset: 0x20
	public UISprite bg; //Field offset: 0x28
	public UISprite overlay; //Field offset: 0x30
	public UILabel label; //Field offset: 0x38
	public String[] iconPaths; //Field offset: 0x40
	public WidgetLayout contentLayout; //Field offset: 0x48
	public WidgetLayout[] columnLayouts; //Field offset: 0x50
	public bool squareIcon; //Field offset: 0x58
	public bool useSmallLabel; //Field offset: 0x59
	public int maxWidth; //Field offset: 0x5C
	public UIKitButtonSizeSettings[] sizes; //Field offset: 0x60
	public UIKitButtonSizeSettings settings; //Field offset: 0x68

	public UIKitButtonSizeApplier() { }

	public void Apply(UIKitButtonSizeSettings 丆专丆七丛丁丆万丂) { }

	private void OnEnable() { }

	public void Relayout() { }

	public void SetSize(int 丏丛七专三丕丆世一) { }

	internal bool 丄下丟丑世丛丘与丞(UILabel 下丑丞丛丛丏世丐丆) { }

	internal static bool 丄下丟丑世丛丘与丞(UILabel 下丑丞丛丛丏世丐丆, int 丕丏三与丑丞丝一下, int 三丄丏丏丙世丑丆丈, float 专与丛七丈与丌不丘) { }

	internal static bool 专丆且且丅丒丗不东(GameObject 不丌丕三丛丘万丙丐, UILabel 下丑丞丛丛丏世丐丆) { }

}
