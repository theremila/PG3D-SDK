//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Table")]
public class UITable : UIWidgetContainer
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

	internal enum 且上丕东丟万东丁业 : int
	{
		Down = 0,
		Up = 1,
	}

	public int columns; //Field offset: 0x20
	public 且上丕东丟万东丁业 direction; //Field offset: 0x24
	public 下丑丐丞东上与丂丙 sorting; //Field offset: 0x28
	public 与与丗丟下丌丟丙丛 pivot; //Field offset: 0x2C
	public 与与丗丟下丌丟丙丛 cellAlignment; //Field offset: 0x30
	public bool hideInactive; //Field offset: 0x34
	public bool keepWithinPanel; //Field offset: 0x35
	[Header("Rilisoft (костыль)")]
	public bool centerLastLine; //Field offset: 0x36
	public Vector2 padding; //Field offset: 0x38
	public 丏丁专不丐丈丘丗东 onReposition; //Field offset: 0x40
	public Comparison<Transform> onCustomSort; //Field offset: 0x48
	protected UIPanel 丈丕丁与不丑业东丁; //Field offset: 0x50
	protected bool 丟三丗七不丄丐丛丒; //Field offset: 0x58
	protected bool 丝丄下丝不万一丆世; //Field offset: 0x59

	public bool 丌丕丁丑丑专丟丄业
	{
		 set { } //Length: 19
	}

	public UITable() { }

	public List<Transform> GetChildList() { }

	protected override void LateUpdate() { }

	private void OnValidate() { }

	[ContextMenu("Execute")]
	public override void Reposition() { }

	public void set_repositionNow(bool 丞丟丟上七丗不下丐) { }

	protected override void Start() { }

	protected override void 丆丘丈丈丑上业与丗(List<Transform> 且不世丌丄丘丁丄丈) { }

	protected override void 东不丞东丂不丄不丕() { }

	protected void 东世七丄万世一丏且(List<Transform> 上丒丝上一且丏下丒) { }

}
