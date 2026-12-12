//Type is in global namespace

public class ClanTankBuildBase : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ClanTankPlaceableItemPoint, Boolean> <>9__17_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 三丆丏与丌丟不不丄(ClanTankPlaceableItemPoint x) { }

	}

	[CompilerGenerated]
	private sealed class 七东东上下下不丏万
	{
		public string category; //Field offset: 0x10
		public string subcategory; //Field offset: 0x18

		public 七东东上下下不丏万() { }

		internal bool 丈丁七下丆丘丞丛不(ClanTankPlaceableItemPoint x) { }

	}

	public static ClanTankBuildBase instance; //Field offset: 0x0
	public List<ClanTankPlaceableItemPoint> itemPoints; //Field offset: 0x50
	public ClanTankPlaceableItemPoint selectedItemPoint; //Field offset: 0x58
	[CompilerGenerated]
	private Action 丏丄七丞专丈丅三世; //Field offset: 0x60
	public bool clickOnPointEnabled; //Field offset: 0x68
	private 丁丗七丛丑万三丙三 丂丘丄世东丗世丄七; //Field offset: 0x70
	private readonly List<ClanTankEquipInfo> 丝丕丑丂丕且万丛下; //Field offset: 0x78

	internal event Action 丏丄七丞专丈丅三世
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	public ClanTankBuildBase() { }

	private void Awake() { }

	[ContextMenu("CollectItemPints")]
	public void CollectItemPints() { }

	public ClanTankPlaceableItemPoint GetNearestPlaceableItemPoint(Vector3 专丙专丄丝三丗东东) { }

	public ClanTankPlaceableItemPoint GetPlaceablePointById(int 业丂一丛丈不且业丈) { }

	private void OnDestroy() { }

	public void OnSelectItemPoint(ClanTankPlaceableItemPoint 丞东丞丑丙丄丅上丅) { }

	private void Start() { }

	public void UpdateView() { }

	private void 丁七丈上丕丞丟丞丒(PlaceableItemSettings 丏丂丈丂三丑丁丛丆) { }

	private void 丂下世丈丄一丗丄东() { }

	private void 七丌下一丞丟一丆丒(string 丗一专丁不丘下丞东, string 丝丞丌上丟丏丁一丂) { }

	[CompilerGenerated]
	internal void 丄丏丛丄一丐丝丈万(Action 丞丟丙丅下万丒丙七) { }

	private void 丅下七丐三丆业万丞() { }

	private void 丏专一丙一下丒丑且() { }

	[CompilerGenerated]
	internal void 丘丛三七丂丗上丝东(Action 丞丟丙丅下万丒丙七) { }

	internal void 丞丕业丟丕丞与上丁(List<ClanTankEquipInfo> 上丗丝万七丅丏万且) { }

	private void 丟七丌与丄丙三丌且(int 丝下丏丕丆丂万丑上) { }

}
