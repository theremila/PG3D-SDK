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

		internal bool 丗丄丆三丝丕丞丝丈(ClanTankPlaceableItemPoint x) { }

	}

	[CompilerGenerated]
	private sealed class 丆丁丑丈且丛且三专
	{
		public string category; //Field offset: 0x10
		public string subcategory; //Field offset: 0x18

		public 丆丁丑丈且丛且三专() { }

		internal bool 丙万丟丝三丄下丛丒(ClanTankPlaceableItemPoint x) { }

	}

	public static ClanTankBuildBase instance; //Field offset: 0x0
	public List<ClanTankPlaceableItemPoint> itemPoints; //Field offset: 0x50
	public ClanTankPlaceableItemPoint selectedItemPoint; //Field offset: 0x58
	[CompilerGenerated]
	private Action 丙丄丄丂一丁上上世; //Field offset: 0x60
	public bool clickOnPointEnabled; //Field offset: 0x68
	private 丞丆丝与丆丑下与业 丌丌丏世丌丝丟上丙; //Field offset: 0x70
	private readonly List<ClanTankEquipInfo> 丄丈丅且丁不三丘丞; //Field offset: 0x78

	internal event Action 丙丄丄丂一丁上上世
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

	public ClanTankPlaceableItemPoint GetNearestPlaceableItemPoint(Vector3 丗与丒三丏丈丈丞业) { }

	public ClanTankPlaceableItemPoint GetPlaceablePointById(int 丏丂丕丙丗世丂业丛) { }

	private void OnDestroy() { }

	public void OnSelectItemPoint(ClanTankPlaceableItemPoint 且丆一丅一丛丙丟专) { }

	private void Start() { }

	public void UpdateView() { }

	private void 丄丑丂专下丅丈丄丐(string 丛丄丏丛丟丐不丞丐, string 万上丕丞丒万丑丘业) { }

	[CompilerGenerated]
	internal void 丅七丄下七与万丆丄(Action 丞丟丟上七丗不下丐) { }

	private void 丅丑一且三丈万三丘(int 专丗丘一丏丈丌东丌) { }

	private void 不丟丈一丙万丘丆且() { }

	private void 与丈丏丞下丄丞不丙() { }

	[CompilerGenerated]
	internal void 丑丛丆丏下丌上丆与(Action 丞丟丟上七丗不下丐) { }

	private void 丒三丞三丏丕与丟丏() { }

	private void 丙三丘丏专丒下且丏(PlaceableItemSettings 丏丆业业丘东下三丁) { }

	internal void 业丈下丞丁上丟丅丝(List<ClanTankEquipInfo> 丗不专下丒丗丞丝丄) { }

}
