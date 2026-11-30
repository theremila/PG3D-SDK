//Type is in global namespace

[ExecuteInEditMode]
public class HintedObject : MonoBehaviour
{
	internal enum 丝丞丘丞世丝丏下丂 : int
	{
		botRight = 0,
		botCenter = 1,
		botLeft = 2,
		leftBot = 3,
		leftCenter = 4,
		leftTop = 5,
		rightTop = 6,
		rightCenter = 7,
		rightBot = 8,
		topLeft = 9,
		topCenter = 10,
		topRight = 11,
	}

	public int fontSize; //Field offset: 0x20
	public string term; //Field offset: 0x28
	public float timeToShowHint; //Field offset: 0x30
	public MenuHintObject hintObj; //Field offset: 0x38
	public Vector3 position; //Field offset: 0x40
	public 丝丞丘丞世丝丏下丂 arrowPos; //Field offset: 0x4C
	public bool showOnPress; //Field offset: 0x50
	public bool preview; //Field offset: 0x51
	private float 丞丐丞丕丙丟丐专丛; //Field offset: 0x54
	private bool 上丘东丕且不丝下万; //Field offset: 0x58
	private Transform 丑丒丂不丝丛丗丞丐; //Field offset: 0x60
	private bool 丕丌丒与且丆丘上丟; //Field offset: 0x68

	public HintedObject() { }

	public void CloseHint() { }

	private void OnPress(bool 丏不七丁丑丞东丁下) { }

	public void ShowHint() { }

	private void Update() { }

}
