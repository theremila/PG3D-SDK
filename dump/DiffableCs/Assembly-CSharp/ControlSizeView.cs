//Type is in global namespace

internal sealed class ControlSizeView : MonoBehaviour
{
	public UISprite[] buttons; //Field offset: 0x20
	public SettingsToggleButtons leftHandPanel; //Field offset: 0x28
	public UISlider slider; //Field offset: 0x30
	public UISlider sliderAlpha; //Field offset: 0x38
	public GameObject slidersBackground; //Field offset: 0x40

	public ControlSizeView() { }

}
