//Type is in global namespace

public class EndlessScrollDynamic : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<EndlessScrollCellDynamic, Int32> <>9__39_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 丈丞一丑丐世丆丌丙(EndlessScrollCellDynamic x) { }

	}

	[CompilerGenerated]
	private Action<EndlessScrollCellDynamic> 丈丅东世业丗丙丒不; //Field offset: 0x20
	[CompilerGenerated]
	private Action<Int32> 丆丕丘丕丌丆丂专七; //Field offset: 0x28
	[CompilerGenerated]
	private Action 不丑丞不上丙下下上; //Field offset: 0x30
	[CompilerGenerated]
	private Action 丁丟三丞东丝丁专下; //Field offset: 0x38
	[CompilerGenerated]
	private Action 世万东七丕下万东丘; //Field offset: 0x40
	public MiniPoolMonoBehaviour miniPool; //Field offset: 0x48
	public Transform cellHolder; //Field offset: 0x50
	public Transform poolHolder; //Field offset: 0x58
	public EndlessScrollBar endlessScrollBar; //Field offset: 0x60
	public EndlessScrollCellDynamic cellExample; //Field offset: 0x68
	public UIPanel panel; //Field offset: 0x70
	public UIScrollView scroll; //Field offset: 0x78
	public Transform topBoundGO; //Field offset: 0x80
	public Transform bottomBoundGO; //Field offset: 0x88
	public float boundOffset; //Field offset: 0x90
	public int spacing; //Field offset: 0x94
	public List<EndlessScrollCellDynamic> cellsList; //Field offset: 0x98
	public Dictionary<Transform, EndlessScrollCellDynamic> cellsDictinary; //Field offset: 0xA0
	private int 丁丒丂丞万世下丄世; //Field offset: 0xA8
	public int cellsCount; //Field offset: 0xAC
	private int 丞专丗丝上丞七三丗; //Field offset: 0xB0
	private int 丈丙丌丝丗与丄丌丐; //Field offset: 0xB4
	[SerializeField]
	private bool useCustomInitialPosition; //Field offset: 0xB8
	[SerializeField]
	private Vector3 initialPosition; //Field offset: 0xBC
	private Vector3 丂丈丞与丒丅一不万; //Field offset: 0xC8
	private int 与丗丕一一丆丕七三; //Field offset: 0xD4
	public int scrollToTest; //Field offset: 0xD8

	public event Action 丁丟三丞东丝丁专下
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action<Int32> 丆丕丘丕丌丆丂专七
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<EndlessScrollCellDynamic> 丈丅东世业丗丙丒不
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action 不丑丞不上丙下下上
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 世万东七丕下万东丘
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public int 丕丙丞丄世丈丘丟丄
	{
		 get { } //Length: 7
	}

	public int 丙七丟丈专丕且丂且
	{
		 get { } //Length: 7
	}

	public int 东丙丛丟丞丘一丛业
	{
		 get { } //Length: 7
	}

	public EndlessScrollDynamic() { }

	[CompilerGenerated]
	public void add_onPanelMoving(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void add_onSelectCell(Action<Int32> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void add_onUpdateCell(Action<EndlessScrollCellDynamic> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void add_OnWrapBack(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void add_OnWrapForward(Action 丞丟丟上七丗不下丐) { }

	public void Clear() { }

	public int get_CurrentMaxIndex() { }

	public int get_CurrentMinIndex() { }

	public int get_ItemsCount() { }

	public EndlessScrollCellDynamic GetCellByIndex(int 丏丛七专三丕丆世一) { }

	public int GetSelected() { }

	public float GetWorldHalfSize(UIWidget 东丟丏业丅且丞一一) { }

	public float GetWorldSize(UIWidget 东丟丏业丅且丞一一) { }

	public void Init(int 丏与丘丞专万一不丌, int 七丅丐三丙七丗丐丅 = 0) { }

	private void LateUpdate() { }

	[CompilerGenerated]
	public void remove_onPanelMoving(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void remove_onSelectCell(Action<Int32> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void remove_onUpdateCell(Action<EndlessScrollCellDynamic> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void remove_OnWrapBack(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void remove_OnWrapForward(Action 丞丟丟上七丗不下丐) { }

	[ContextMenu("Scroll To Test")]
	public void ScrollToTest() { }

	public void SetBounds() { }

	public void SetCountAndMoveIndexes(int 丏与丘丞专万一不丌, bool 丕三世丏丟丅丕丆丙) { }

	public void SetCountFromIndex(int 丏与丘丞专万一不丌, int 丑丙丙且丒世丌丁丛) { }

	public void SetSelected(int 丏丛七专三丕丆世一) { }

	public void ToCell(int 丏丛七专三丕丆世一) { }

	public void ToEnd() { }

	public void ToStart() { }

	public void UpdateCells() { }

	private void 丂万丌丒三丐业世与(EndlessScrollCellDynamic 丐下丝丁丁丏丆万丁) { }

	internal void 丂下丗丂一三下丄业() { }

	internal void 丅丒东丛下一七丅下(int 七丅丐三丙七丗丐丅 = 0, bool 一业万上丝丟三东下 = true) { }

	internal void 万丘丟一且下丄一七() { }

	private void 万业丑上丘丕丘丝业(int 万业丝不丈且丒三与) { }

	internal void 丒与与丌三世与丞七() { }

	private void 丒世丕丑丄丄万丐丅(EndlessScrollCellDynamic 丐下丝丁丁丏丆万丁) { }

	private void 业丐丗丄业且丛七丒(EndlessScrollCellDynamic 丐下丝丁丁丏丆万丁, int 专上不丞丕丝丄丄不) { }

	private EndlessScrollCellDynamic 业丛与丅七上东下世() { }

	[CompilerGenerated]
	private bool 丛丑丈与丅一丏且丕(EndlessScrollCellDynamic 丈丞丗丞丞丂世丆丒) { }

	[CompilerGenerated]
	private bool 丟丛丗专丈丘丛丐丅(EndlessScrollCellDynamic 丈丞丗丞丞丂世丆丒) { }

}
