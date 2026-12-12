//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Table")]
public class UITable : UIWidgetContainer
{
	internal enum 上七七丑丂丌下丛丌 : int
	{
		Down = 0,
		Up = 1,
	}

	internal sealed class 丒丄东丛七丛丄丟丟 : MulticastDelegate
	{

		public 丒丄东丛七丛丄丟丟(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override void Invoke() { }

	}

	internal enum 丝业与丆且七丗业丐 : int
	{
		None = 0,
		Alphabetic = 1,
		Horizontal = 2,
		Vertical = 3,
		Custom = 4,
	}

	public int columns; //Field offset: 0x20
	public 上七七丑丂丌下丛丌 direction; //Field offset: 0x24
	public 丝业与丆且七丗业丐 sorting; //Field offset: 0x28
	public 丄丗丕一丘丟丌丝专 pivot; //Field offset: 0x2C
	public 丄丗丕一丘丟丌丝专 cellAlignment; //Field offset: 0x30
	public bool hideInactive; //Field offset: 0x34
	public bool keepWithinPanel; //Field offset: 0x35
	[Header("Rilisoft (костыль)")]
	public bool centerLastLine; //Field offset: 0x36
	public Vector2 padding; //Field offset: 0x38
	public 丒丄东丛七丛丄丟丟 onReposition; //Field offset: 0x40
	public Comparison<Transform> onCustomSort; //Field offset: 0x48
	protected UIPanel 专丟不丆一七专丛东; //Field offset: 0x50
	protected bool 七丙丏丝丘东丈且且; //Field offset: 0x58
	protected bool 丗丅丆业丐上上丒三; //Field offset: 0x59

	public bool 世业丌丛丌丈丌万丈
	{
		 set { } //Length: 19
	}

	public UITable() { }

	public List<Transform> GetChildList() { }

	protected override void LateUpdate() { }

	private void OnValidate() { }

	[ContextMenu("Execute")]
	public override void Reposition() { }

	public void set_repositionNow(bool 丞丟丙丅下万丒丙七) { }

	protected override void Start() { }

	protected void 丅丁三丑丑一丒丟丞(List<Transform> 且与丄丁七且世与下) { }

	protected override void 下丝一东丟业丈丑上(List<Transform> 丞世丟丐丄丆一不丞) { }

	protected override void 丝丞丄下丝且丞丙丒() { }

}
