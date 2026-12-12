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

		internal bool 不丅丗丂丏不丐东万(UIWidget x) { }

	}

	[CompilerGenerated]
	private sealed class 丐万专丄东丁下三丆
	{
		public Func<GameObject, Int32> sorter; //Field offset: 0x10

		public 丐万专丄东丁下三丆() { }

		internal int 上丙丏丘上与世三一(UIWidget w) { }

	}

	public 丏万丂万丈万且下不 layoutType; //Field offset: 0x20
	public float spacing; //Field offset: 0x24
	public bool addAditinalSpacing; //Field offset: 0x28
	[FormerlySerializedAs("useHalfSize")]
	public bool elementPivotAtCenter; //Field offset: 0x29
	public UIWidget sizeRessiver; //Field offset: 0x30
	public WidgetPositioner widgetPositioner; //Field offset: 0x38
	public List<UIWidget> widgets; //Field offset: 0x40

	public WidgetLayout() { }

	public void AddElement(UIWidget 一丟业丝七丕与三东) { }

	public void AddElement(MonoBehaviour 与丘丒丑丅且丟丄丑) { }

	public void AddElement(GameObject 与丘丒丑丅且丟丄丑) { }

	public void CollectWidgets() { }

	public int GetCount() { }

	public float GetSize(UIWidget 一丟业丝七丕与三东) { }

	public float GetSize() { }

	public void RemoveAll(bool 专与丂丙丅万东丂丘) { }

	public void RemoveElement(MonoBehaviour 与丘丒丑丅且丟丄丑) { }

	public void RemoveElement(GameObject 与丘丒丑丅且丟丄丑) { }

	public void RemoveElement(UIWidget 一丟业丝七丕与三东, bool 专与丂丙丅万东丂丘) { }

	[ContextMenu("Reposition")]
	public void Reposition() { }

	private void 上丆且丈东丆丑业七(float 丞丟丙丅下万丒丙七) { }

	internal void 下丝一东丟业丈丑上(Func<GameObject, Int32> 万一七丙丙丘丛专丕) { }

	private Vector3 丒世丁丁专丌业丄世(UIWidget 一丟业丝七丕与三东) { }

	internal void 丘丐丝丅丑丅丄丟丟(UIWidget 一丟业丝七丕与三东, int 东三丑丗丟丟丑丘与) { }

}
