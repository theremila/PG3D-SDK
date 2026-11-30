//Type is in global namespace

public class BlueRedButtonController : MonoBehaviour
{
	public UIButton blueButton; //Field offset: 0x20
	public UIButton redButton; //Field offset: 0x28
	public bool isBlueAvalible; //Field offset: 0x30
	public bool isRedAvalible; //Field offset: 0x31
	public int countBlue; //Field offset: 0x34
	public int countRed; //Field offset: 0x38

	public BlueRedButtonController() { }

	private void Start() { }

	private void Update() { }

}
