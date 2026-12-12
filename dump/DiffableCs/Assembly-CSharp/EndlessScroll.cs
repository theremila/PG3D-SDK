//Type is in global namespace

public class EndlessScroll : MonoBehaviour
{
	internal sealed class 丂丆丌下丐与丙丒专 : MulticastDelegate
	{

		public 丂丆丌下丐与丙丒专(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(EndlessScrollCell 丗丞丏与万业丘专业, AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override bool EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

		public override bool Invoke(EndlessScrollCell 丗丞丏与万业丘专业) { }

	}

	[CompilerGenerated]
	private sealed class 丒万丁丐三万七丒丌
	{
		public int index; //Field offset: 0x10
		public EndlessScroll <>4__this; //Field offset: 0x18

		public 丒万丁丐三万七丒丌() { }

		internal bool 七下丅丕业丑丈与丗(EndlessScrollCell x) { }

		internal bool 与丛丞丄丝世丅上世(EndlessScrollCell x) { }

	}

	[CompilerGenerated]
	private Action<EndlessScrollCell> 丞一丏丒世一七丕丑; //Field offset: 0x20
	[CompilerGenerated]
	private Action<Int32> 东丟下一丙丆丞丂丌; //Field offset: 0x28
	public MiniPoolMonoBehaviour miniPool; //Field offset: 0x30
	public EndlessScrollBar endlessScrollBar; //Field offset: 0x38
	public EndlessScrollCell cellExample; //Field offset: 0x40
	public UIPanel panel; //Field offset: 0x48
	public UIScrollView scroll; //Field offset: 0x50
	public Transform topBoundGO; //Field offset: 0x58
	public Transform bottomBoundGO; //Field offset: 0x60
	public int cellSize; //Field offset: 0x68
	public int cellCountInRow; //Field offset: 0x6C
	public float scrollOnLastRowValue; //Field offset: 0x70
	public float boundsOffsetFactor; //Field offset: 0x74
	public int additionalRows; //Field offset: 0x78
	private int 丅且丗丞丅丈东丕丈; //Field offset: 0x7C
	private int 业上丆丂丈丞丄丂东; //Field offset: 0x80
	private int 丅丛丑丛世丄一七丟; //Field offset: 0x84
	private int 专且丌丟丞丗丂丘丒; //Field offset: 0x88
	public List<EndlessScrollCell> cellsList; //Field offset: 0x90
	public Dictionary<Transform, EndlessScrollCell> cellsDictinary; //Field offset: 0x98
	private int 丏丒丘丑丕丈丟业丞; //Field offset: 0xA0
	public 丂丆丌下丐与丙丒专 canSelectDelegate; //Field offset: 0xA8

	public event Action<Int32> 东丟下一丙丆丞丂丌
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<EndlessScrollCell> 丞一丏丒世一七丕丑
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public int 丄丅丅不一丘丌丑丄
	{
		 get { } //Length: 7
	}

	public int 世七不丝与丟丈东丛
	{
		 get { } //Length: 171
	}

	public int 东丁丐东七专与丒丛
	{
		 get { } //Length: 7
	}

	public int 丝东三丏三七丄与丅
	{
		 get { } //Length: 7
	}

	public EndlessScroll() { }

	[CompilerGenerated]
	public void add_onSelectCell(Action<Int32> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void add_onUpdateCell(Action<EndlessScrollCell> 丞丟丙丅下万丒丙七) { }

	public void Clear() { }

	public int get_CurrentMaxIndex() { }

	public int get_CurrentMinIndex() { }

	public int get_ItemsCount() { }

	public int get_visibleRows() { }

	public EndlessScrollCell GetSelectedCell() { }

	public int GetSelectedIndex() { }

	public void Init(int 丕丈丑丄丂丐丑上丏, int 丁丞七丆丙丈且一万 = 0, bool 丌丛且丄东丟丐丌东 = true) { }

	[CompilerGenerated]
	public void remove_onSelectCell(Action<Int32> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void remove_onUpdateCell(Action<EndlessScrollCell> 丞丟丙丅下万丒丙七) { }

	public void SetBounds(float 丝丞丄丄业丟丌丁一) { }

	public void SetSelected(int 东三丑丗丟丟丑丘与) { }

	public void ToCell(int 东三丑丗丟丟丑丘与) { }

	public void ToEnd() { }

	public void ToStart() { }

	public void UpdateCells() { }

	internal void 丂世丕七丆丞东与上() { }

	private int 三丒丕丑丗七丆上丏(bool 丌下丕专丆一丂丒丘) { }

	private int 三且三丁丙丈上丗丝(int 东三丑丗丟丟丑丘与) { }

	private void 下丒丝下丛丄世且东() { }

	private EndlessScrollCell 与丅七丝上丄万丌丘() { }

	[CompilerGenerated]
	private bool 与丆丆七丈丈丙且专(EndlessScrollCell 丛丟丆丅丆丞丟丗丁) { }

	private void 丏丘丞丗与七七下丟(UIPanel 与丛丆丌与丞丂丗丐) { }

	private void 丐与丄七业万万丄丞(EndlessScrollCell 丗丞丏与万业丘专业, int 丌与下丁丛三丒业一) { }

	private int 丒丁丁丁丂七丘丞万(int 东三丑丗丟丟丑丘与) { }

	private void 世七且丈万下东丐丟(int 丁丞七丆丙丈且一万 = 0, bool 七与且丆专丗东下且 = true) { }

	private void 业万不丁世丟下丕东(EndlessScrollCell 丗丞丏与万业丘专业) { }

	private void 东一丟丆丌丒七丅丕(EndlessScrollCell 丗丞丏与万业丘专业) { }

	private void 丟丒丈丁七丞万丁万(int 丕东丙丑丅业丄且不, int 丒丝一专与七丛且丝) { }

	private void 丟世业七丒丌丙不丕() { }

}
