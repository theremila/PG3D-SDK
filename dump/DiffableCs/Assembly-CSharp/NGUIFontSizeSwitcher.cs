//Type is in global namespace

public class NGUIFontSizeSwitcher : MonoBehaviour
{
	[Header("Target Labels")]
	[SerializeField]
	[Tooltip("Add the UILabels you want to affect here.")]
	private List<UILabel> targetLabels; //Field offset: 0x20
	[Header("Font Sizes")]
	[SerializeField]
	[Tooltip("Font size to use when an NGUI prebaked font (Bitmap Font) is active.")]
	private int prebakedFontSize; //Field offset: 0x28
	[SerializeField]
	[Tooltip("Font size to use when a Unity dynamic font (True Type Font) is active.")]
	private int dynamicFontSize; //Field offset: 0x2C
	private bool 丆七丘丂丆三丟一世; //Field offset: 0x30

	public NGUIFontSizeSwitcher() { }

	private void LateUpdate() { }

	private void OnEnable() { }

	public void UpdateFontSizes() { }

	private void 丛世不不丝专七丅一() { }

}
