//Type is in global namespace

public class ChooseBoxNGUIController : MonoBehaviour
{
	public List<UILabel> unlockPrice; //Field offset: 0x20
	public MultipleToggleButton difficultyToggle; //Field offset: 0x28
	public GameObject allInterfaceHolder; //Field offset: 0x30
	public UIButton backButton; //Field offset: 0x38
	public UIButton startButton; //Field offset: 0x40
	public UIButton unlockButton; //Field offset: 0x48
	public GameObject grid; //Field offset: 0x50
	public Transform ScrollTransform; //Field offset: 0x58
	public GameObject SelectMapPanel; //Field offset: 0x60
	public int selectIndexMap; //Field offset: 0x68
	public int countMap; //Field offset: 0x6C
	public float widthCell; //Field offset: 0x70

	public ChooseBoxNGUIController() { }

	private void Start() { }

	private void Update() { }

}
