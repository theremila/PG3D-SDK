namespace CubicId.Sdk.UI;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
internal sealed class TextTrailingIcon : MonoBehaviour
{
	[SerializeField]
	private TMP_Text text; //Field offset: 0x20
	[SerializeField]
	private float spacing; //Field offset: 0x28
	private DrivenRectTransformTracker _tracker; //Field offset: 0x2C

	public TextTrailingIcon() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnTextChanged(object changed) { }

	private void Place() { }

}
