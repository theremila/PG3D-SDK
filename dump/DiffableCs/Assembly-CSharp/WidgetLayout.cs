//Type is in global namespace

public class WidgetLayout : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UIWidget, Boolean> <>9__13_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 专丌丟丛不丟上丌一(UIWidget x) { }

	}

	[CompilerGenerated]
	private sealed class 万七上丂丝丑丄丂下
	{
		public Func<GameObject, Int32> sorter; //Field offset: 0x10

		public 万七上丂丝丑丄丂下() { }

		internal int 丗一丐世专丙万丑丘(UIWidget w) { }

	}

	public 丟丕丝丝丅与丘丆丕 layoutType; //Field offset: 0x20
	public float spacing; //Field offset: 0x24
	public bool addAditinalSpacing; //Field offset: 0x28
	[FormerlySerializedAs("useHalfSize")]
	public bool elementPivotAtCenter; //Field offset: 0x29
	public UIWidget sizeRessiver; //Field offset: 0x30
	public WidgetPositioner widgetPositioner; //Field offset: 0x38
	public List<UIWidget> widgets; //Field offset: 0x40

	public WidgetLayout() { }

	public void AddElement(UIWidget 东丟丏业丅且丞一一) { }

	public void AddElement(MonoBehaviour 上丞丑丂业丟丄上丞) { }

	public void AddElement(GameObject 上丞丑丂业丟丄上丞) { }

	public void CollectWidgets() { }

	public int GetCount() { }

	public float GetSize(UIWidget 东丟丏业丅且丞一一) { }

	public float GetSize() { }

	public void RemoveAll(bool 丈丑七七丐七丆七丙) { }

	public void RemoveElement(MonoBehaviour 上丞丑丂业丟丄上丞) { }

	public void RemoveElement(GameObject 上丞丑丂业丟丄上丞) { }

	public void RemoveElement(UIWidget 东丟丏业丅且丞一一, bool 丈丑七七丐七丆七丙) { }

	[ContextMenu("Reposition")]
	public void Reposition() { }

	internal void 丁东丝七丏丑下与与(UIWidget 东丟丏业丅且丞一一, int 丏丛七专三丕丆世一) { }

	private Vector3 丅丂万丁业业上丟丗(UIWidget 东丟丏业丅且丞一一) { }

	internal void 丆丘丈丈丑上业与丗(Func<GameObject, Int32> 七丁丒与丒丌与丝不) { }

	private void 丏与丆上丞丅与上丗(float 丞丟丟上七丗不下丐) { }

}
