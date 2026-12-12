//Type is in global namespace

[ExecuteInEditMode]
public class HintedObject : MonoBehaviour
{
	internal enum 丐丈专一丁专一丛丑 : int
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
	public 丐丈专一丁专一丛丑 arrowPos; //Field offset: 0x4C
	public bool showOnPress; //Field offset: 0x50
	public bool preview; //Field offset: 0x51
	private float 丙世万丟丞丅上与丂; //Field offset: 0x54
	private bool 且不丘丞七丞丐七丛; //Field offset: 0x58
	private Transform 丘丗丙丞世且丕丁且; //Field offset: 0x60
	private bool 丛东丅丑丅且丒丕与; //Field offset: 0x68

	public HintedObject() { }

	public void CloseHint() { }

	private void OnPress(bool 上丝上丏丟丑万丘丂) { }

	public void ShowHint() { }

	private void Update() { }

}
