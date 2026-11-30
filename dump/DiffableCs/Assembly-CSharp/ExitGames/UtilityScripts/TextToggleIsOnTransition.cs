namespace ExitGames.UtilityScripts;

[RequireComponent(typeof(Text))]
public class TextToggleIsOnTransition : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public Toggle toggle; //Field offset: 0x20
	private Text _text; //Field offset: 0x28
	public Color NormalOnColor; //Field offset: 0x30
	public Color NormalOffColor; //Field offset: 0x40
	public Color HoverOnColor; //Field offset: 0x50
	public Color HoverOffColor; //Field offset: 0x60
	private bool isHover; //Field offset: 0x70

	public TextToggleIsOnTransition() { }

	public void OnDisable() { }

	public void OnEnable() { }

	public override void OnPointerEnter(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	public void OnValueChanged(bool isOn) { }

}
