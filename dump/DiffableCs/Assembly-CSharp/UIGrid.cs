//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Grid")]
public class UIGrid : UIWidgetContainer
{
	internal enum 下丑丐丞东上与丂丙 : int
	{
		None = 0,
		Alphabetic = 1,
		Horizontal = 2,
		Vertical = 3,
		Custom = 4,
	}

	internal sealed class 丏丁专不丐丈丘丗东 : MulticastDelegate
	{

		public 丏丁专不丐丈丘丗东(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke() { }

	}

	internal enum 丗世与专丐丅丝不不 : int
	{
		Horizontal = 0,
		Vertical = 1,
		CellSnap = 2,
	}

	public 丗世与专丐丅丝不不 arrangement; //Field offset: 0x20
	public 下丑丐丞东上与丂丙 sorting; //Field offset: 0x24
	public 与与丗丟下丌丟丙丛 pivot; //Field offset: 0x28
	public int maxPerLine; //Field offset: 0x2C
	public float cellWidth; //Field offset: 0x30
	public float cellHeight; //Field offset: 0x34
	public bool animateSmoothly; //Field offset: 0x38
	public bool hideInactive; //Field offset: 0x39
	public bool keepWithinPanel; //Field offset: 0x3A
	public 丏丁专不丐丈丘丗东 onReposition; //Field offset: 0x40
	public Comparison<Transform> onCustomSort; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private bool sorted; //Field offset: 0x50
	protected bool 丝丄下丝不万一丆世; //Field offset: 0x51
	protected UIPanel 丈丕丁与不丑业东丁; //Field offset: 0x58
	protected bool 丟三丗七不丄丐丛丒; //Field offset: 0x60

	public bool 丌丕丁丑丑专丟丄业
	{
		 set { } //Length: 19
	}

	public UIGrid() { }

	public void AddChild(Transform 丛丝丄丒丝丘丗丟丝) { }

	public void AddChild(Transform 丛丝丄丒丝丘丗丟丝, bool 丂且丄且丙丂下丁丂) { }

	public void ConstrainWithinPanel() { }

	public Transform GetChild(int 丏丛七专三丕丆世一) { }

	public List<Transform> GetChildList() { }

	public List<Transform> GetChildList(string 丆丅下专丝一丁世丟) { }

	public int GetIndex(Transform 丛丝丄丒丝丘丗丟丝) { }

	private void OnValidate() { }

	public bool RemoveChild(Transform 丑世万丝与上七丗丗) { }

	[ContextMenu("Execute")]
	public override void Reposition() { }

	public void set_repositionNow(bool 丞丟丟上七丗不下丐) { }

	public static int SortByName(Transform 丛一丑三一下丌世与, Transform 丆丅专一丑世丕丞丟) { }

	public static int SortHorizontal(Transform 丛一丑三一下丌世与, Transform 丆丅专一丑世丕丞丟) { }

	public static int SortVertical(Transform 丛一丑三一下丌世与, Transform 丆丅专一丑世丕丞丟) { }

	protected override void Start() { }

	protected override void Update() { }

	protected override void 丆丘丈丈丑上业与丗(List<Transform> 且不世丌丄丘丁丄丈) { }

	protected override void 专丌与丑丟丐丄不业(List<Transform> 且不世丌丄丘丁丄丈) { }

	protected override void 东不丞东丂不丄不丕() { }

}
