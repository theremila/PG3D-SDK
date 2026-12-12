//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Grid")]
public class UIGrid : UIWidgetContainer
{
	internal sealed class 丒丄东丛七丛丄丟丟 : MulticastDelegate
	{

		public 丒丄东丛七丛丄丟丟(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke() { }

	}

	internal enum 东丂丗七丑丗丗丕三 : int
	{
		Horizontal = 0,
		Vertical = 1,
		CellSnap = 2,
	}

	internal enum 丝业与丆且七丗业丐 : int
	{
		None = 0,
		Alphabetic = 1,
		Horizontal = 2,
		Vertical = 3,
		Custom = 4,
	}

	public 东丂丗七丑丗丗丕三 arrangement; //Field offset: 0x20
	public 丝业与丆且七丗业丐 sorting; //Field offset: 0x24
	public 丄丗丕一丘丟丌丝专 pivot; //Field offset: 0x28
	public int maxPerLine; //Field offset: 0x2C
	public float cellWidth; //Field offset: 0x30
	public float cellHeight; //Field offset: 0x34
	public bool animateSmoothly; //Field offset: 0x38
	public bool hideInactive; //Field offset: 0x39
	public bool keepWithinPanel; //Field offset: 0x3A
	public 丒丄东丛七丛丄丟丟 onReposition; //Field offset: 0x40
	public Comparison<Transform> onCustomSort; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private bool sorted; //Field offset: 0x50
	protected bool 丗丅丆业丐上上丒三; //Field offset: 0x51
	protected UIPanel 专丟不丆一七专丛东; //Field offset: 0x58
	protected bool 七丙丏丝丘东丈且且; //Field offset: 0x60

	public bool 世业丌丛丌丈丌万丈
	{
		 set { } //Length: 19
	}

	public UIGrid() { }

	public void AddChild(Transform 丝丏丗丛专不丅丗丘) { }

	public void AddChild(Transform 丝丏丗丛专不丅丗丘, bool 丒东七且不丈丈七丂) { }

	public void ConstrainWithinPanel() { }

	public Transform GetChild(int 东三丑丗丟丟丑丘与) { }

	public List<Transform> GetChildList() { }

	public List<Transform> GetChildList(string 丙丐丈与丁且丟丛丝) { }

	public int GetIndex(Transform 丝丏丗丛专不丅丗丘) { }

	private void OnValidate() { }

	public bool RemoveChild(Transform 丝丟丟下七丟三且丞) { }

	[ContextMenu("Execute")]
	public override void Reposition() { }

	public void set_repositionNow(bool 丞丟丙丅下万丒丙七) { }

	public static int SortByName(Transform 专丈且七世丐不三丕, Transform 丂业上丁七丆丐七且) { }

	public static int SortHorizontal(Transform 专丈且七世丐不三丕, Transform 丂业上丁七丆丐七且) { }

	public static int SortVertical(Transform 专丈且七世丐不三丕, Transform 丂业上丁七丆丐七且) { }

	protected override void Start() { }

	protected override void Update() { }

	protected override void 下丝一东丟业丈丑上(List<Transform> 丞世丟丐丄丆一不丞) { }

	protected override void 丑丞丏丄下丂丐东上(List<Transform> 丞世丟丐丄丆一不丞) { }

	protected override void 丝丞丄下丝且丞丙丒() { }

}
