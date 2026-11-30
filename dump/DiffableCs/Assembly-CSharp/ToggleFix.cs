//Type is in global namespace

public class ToggleFix : MonoBehaviour
{
	public UIToggle toggle; //Field offset: 0x20
	public UIButton button; //Field offset: 0x28
	public UISprite background; //Field offset: 0x30
	public UISprite checkmark; //Field offset: 0x38
	public bool oldState; //Field offset: 0x40
	public bool firstUpdate; //Field offset: 0x41

	public ToggleFix() { }

	private void OnPress() { }

	private void Start() { }

	private void Update() { }

}
