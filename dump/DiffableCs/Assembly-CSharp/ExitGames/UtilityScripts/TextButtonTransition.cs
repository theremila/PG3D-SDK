namespace ExitGames.UtilityScripts;

[RequireComponent(typeof(Text))]
public class TextButtonTransition : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	private Text _text; //Field offset: 0x20
	public Color NormalColor; //Field offset: 0x28
	public Color HoverColor; //Field offset: 0x38

	public TextButtonTransition() { }

	public void Awake() { }

	public override void OnPointerEnter(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

}
