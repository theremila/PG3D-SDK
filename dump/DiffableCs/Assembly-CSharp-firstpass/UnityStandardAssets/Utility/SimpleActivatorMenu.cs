namespace UnityStandardAssets.Utility;

public class SimpleActivatorMenu : MonoBehaviour
{
	public Text camSwitchButton; //Field offset: 0x20
	public GameObject[] objects; //Field offset: 0x28
	private int m_CurrentActiveObject; //Field offset: 0x30

	public SimpleActivatorMenu() { }

	public void NextCamera() { }

	private void OnEnable() { }

}
