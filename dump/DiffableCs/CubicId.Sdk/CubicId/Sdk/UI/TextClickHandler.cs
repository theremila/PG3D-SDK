namespace CubicId.Sdk.UI;

public class TextClickHandler : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	private TextMeshProUGUI _textMeshPro; //Field offset: 0x20

	public TextClickHandler() { }

	private void Awake() { }

	public override void OnPointerClick(PointerEventData eventData) { }

}
