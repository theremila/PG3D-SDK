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

		internal int 丅世专与不丁丐万丄(EndlessScrollCellDynamic x) { }

	}

	[CompilerGenerated]
	private Action<EndlessScrollCellDynamic> 丞一丏丒世一七丕丑; //Field offset: 0x20
	[CompilerGenerated]
	private Action<Int32> 东丟下一丙丆丞丂丌; //Field offset: 0x28
	[CompilerGenerated]
	private Action 丂丛世丗丒丐一万世; //Field offset: 0x30
	[CompilerGenerated]
	private Action 丝丛世丈丝丆丙丗丑; //Field offset: 0x38
	[CompilerGenerated]
	private Action 丘七丅丄丛七丁丞七; //Field offset: 0x40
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
	private int 业上丆丂丈丞丄丂东; //Field offset: 0xA8
	public int cellsCount; //Field offset: 0xAC
	private int 丅丛丑丛世丄一七丟; //Field offset: 0xB0
	private int 专且丌丟丞丗丂丘丒; //Field offset: 0xB4
	[SerializeField]
	private bool useCustomInitialPosition; //Field offset: 0xB8
	[SerializeField]
	private Vector3 initialPosition; //Field offset: 0xBC
	private Vector3 东上业丈世专丝一丅; //Field offset: 0xC8
	private int 丏丒丘丑丕丈丟业丞; //Field offset: 0xD4
	public int scrollToTest; //Field offset: 0xD8

	public event Action 丂丛世丗丒丐一万世
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 丘七丅丄丛七丁丞七
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action<Int32> 东丟下一丙丆丞丂丌
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action 丝丛世丈丝丆丙丗丑
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action<EndlessScrollCellDynamic> 丞一丏丒世一七丕丑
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

	public int 东丁丐东七专与丒丛
	{
		 get { } //Length: 7
	}

	public int 丝东三丏三七丄与丅
	{
		 get { } //Length: 7
	}

	public EndlessScrollDynamic() { }

	[CompilerGenerated]
	public void add_onPanelMoving(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void add_onSelectCell(Action<Int32> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void add_onUpdateCell(Action<EndlessScrollCellDynamic> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void add_OnWrapBack(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void add_OnWrapForward(Action 丞丟丙丅下万丒丙七) { }

	public void Clear() { }

	public int get_CurrentMaxIndex() { }

	public int get_CurrentMinIndex() { }

	public int get_ItemsCount() { }

	public EndlessScrollCellDynamic GetCellByIndex(int 东三丑丗丟丟丑丘与) { }

	public int GetSelected() { }

	public float GetWorldHalfSize(UIWidget 一丟业丝七丕与三东) { }

	public float GetWorldSize(UIWidget 一丟业丝七丕与三东) { }

	public void Init(int 丕丈丑丄丂丐丑上丏, int 丁丞七丆丙丈且一万 = 0) { }

	private void LateUpdate() { }

	[CompilerGenerated]
	public void remove_onPanelMoving(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void remove_onSelectCell(Action<Int32> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void remove_onUpdateCell(Action<EndlessScrollCellDynamic> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void remove_OnWrapBack(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void remove_OnWrapForward(Action 丞丟丙丅下万丒丙七) { }

	[ContextMenu("Scroll To Test")]
	public void ScrollToTest() { }

	public void SetBounds() { }

	public void SetCountAndMoveIndexes(int 丕丈丑丄丂丐丑上丏, bool 丛专丅东与丄丁丏丈) { }

	public void SetCountFromIndex(int 丕丈丑丄丂丐丑上丏, int 丙丄丞世丒丟不与东) { }

	public void SetSelected(int 东三丑丗丟丟丑丘与) { }

	public void ToCell(int 东三丑丗丟丟丑丘与) { }

	public void ToEnd() { }

	public void ToStart() { }

	public void UpdateCells() { }

	internal void 下丒丝下丛丄世且东() { }

	private EndlessScrollCellDynamic 与丅七丝上丄万丌丘() { }

	private void 丐与丄七业万万丄丞(EndlessScrollCellDynamic 丗丞丏与万业丘专业, int 丌与下丁丛三丒业一) { }

	internal void 丗丌丕丏专丟万丒万() { }

	internal void 世七且丈万下东丐丟(int 丁丞七丆丙丈且一万 = 0, bool 七与且丆专丗东下且 = true) { }

	private void 业万不丁世丟下丕东(EndlessScrollCellDynamic 丗丞丏与万业丘专业) { }

	[CompilerGenerated]
	private bool 业丞且三丘丆丄丄丌(EndlessScrollCellDynamic 丛丟丆丅丆丞丟丗丁) { }

	private void 东一丟丆丌丒七丅丕(EndlessScrollCellDynamic 丗丞丏与万业丘专业) { }

	[CompilerGenerated]
	private bool 丞丐上上世且丕万丌(EndlessScrollCellDynamic 丛丟丆丅丆丞丟丗丁) { }

	private void 丟丒丈丁七丞万丁万(int 丕东丙丑丅业丄且不) { }

	internal void 丟世业七丒丌丙不丕() { }

}
