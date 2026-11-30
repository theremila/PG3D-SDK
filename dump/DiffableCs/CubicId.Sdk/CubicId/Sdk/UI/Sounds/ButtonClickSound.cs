namespace CubicId.Sdk.UI.Sounds;

public class ButtonClickSound : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	[Nullable(2)]
	private UIManager _uiManager; //Field offset: 0x20
	[Nullable(2)]
	private AudioSource _audioSource; //Field offset: 0x28

	public ButtonClickSound() { }

	private void OnEnable() { }

	public override void OnPointerClick(PointerEventData eventData) { }

}
