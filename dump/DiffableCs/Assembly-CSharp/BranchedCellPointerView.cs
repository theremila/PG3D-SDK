//Type is in global namespace

internal sealed class BranchedCellPointerView : PGBehaviour
{
	[SerializeField]
	private UIWidget mainWidget; //Field offset: 0x50
	[SerializeField]
	private float xOffset; //Field offset: 0x58
	[SerializeField]
	private float yOffset; //Field offset: 0x5C
	[Header("States")]
	[SerializeField]
	[Space(10)]
	private List<GameObject> state_Active; //Field offset: 0x60
	[SerializeField]
	private List<GameObject> state_NotActive; //Field offset: 0x68
	[Header("Parts")]
	[SerializeField]
	[Space(10)]
	private List<GameObject> topLeftParts; //Field offset: 0x70
	[SerializeField]
	private List<GameObject> topRightParts; //Field offset: 0x78
	[SerializeField]
	private List<GameObject> horizontalParts; //Field offset: 0x80
	[SerializeField]
	private List<GameObject> verticalParts; //Field offset: 0x88
	[SerializeField]
	private List<GameObject> bottomLeftParts; //Field offset: 0x90
	[SerializeField]
	private List<GameObject> bottomRightParts; //Field offset: 0x98
	[SerializeField]
	private List<UIRect> rectsToUpdate; //Field offset: 0xA0
	private Transform 丌丗丙丙上丟丈与且; //Field offset: 0xA8
	private Transform 丄丐与丂丂丄下专丑; //Field offset: 0xB0
	private 与丙丐丄丟万丏专东 业丙七丙丌丝丐七世; //Field offset: 0xB8

	public BranchedCellPointerView() { }

	private void 丒丁万丄与丕一专丆() { }

	internal void 世丅专与且万丌丗七(Transform 且丆丑不丄且丂东与, Transform 丌丆丆丘丞丁一丘且, 与丙丐丄丟万丏专东 丗丞丏与万业丘专业) { }

	private void 东一东东世丏丗丟且() { }

}
