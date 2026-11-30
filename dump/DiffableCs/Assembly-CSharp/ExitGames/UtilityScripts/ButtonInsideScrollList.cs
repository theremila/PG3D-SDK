namespace ExitGames.UtilityScripts;

public class ButtonInsideScrollList : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	private ScrollRect scrollRect; //Field offset: 0x20

	public ButtonInsideScrollList() { }

	private void Start() { }

	private override void UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IPointerUpHandler.OnPointerUp(PointerEventData eventData) { }

}
