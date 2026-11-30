namespace PGCompany.Armory.UI.CollectionViews;

internal class ArmoryGridCollectionView : PGBehaviour, 丂丝与丅与下丅丅且
{
	[CompilerGenerated]
	private Action<丟丑丟一万丑且丐丄> 东丂丕丝丑丌丂丅七; //Field offset: 0x50
	[SerializeField]
	private UIWidget _gridHolder; //Field offset: 0x58
	[SerializeField]
	private EndlessScroll _gridScroll; //Field offset: 0x60
	[SerializeField]
	private List<WeaponsScrollSettings> weaponsScrollSettings; //Field offset: 0x68
	[SerializeField]
	private List<WeaponSetsScrollSettings> weaponSetsScrollSettings; //Field offset: 0x70
	private IReadOnlyList<丟丑丟一万丑且丐丄> 丅丆丏专三七不丝丅; //Field offset: 0x78
	private 丟丑丟一万丑且丐丄 丏丂不业丟丞丌一万; //Field offset: 0x80
	[CompilerGenerated]
	private bool <业丑丁东丛万丝业丂>k__BackingField; //Field offset: 0x88
	private WeaponsScrollSettings 丅丈丁且丈与丟万丏; //Field offset: 0x90
	private WeaponsScrollSettings 东丈丕丟下丘丐万丛; //Field offset: 0x98
	[SerializeField]
	public List<UIRect> weaponRectsToUpdate; //Field offset: 0xA0

	public override event Action<丟丑丟一万丑且丐丄> 东丂丕丝丑丌丂丅七
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override bool 不丝丞业丛丛丝万丈
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public ArmoryGridCollectionView() { }

	[CompilerGenerated]
	public override void add_Selected(Action<丟丑丟一万丑且丐丄> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public override bool get_CanSelectPositions() { }

	public WeaponsScrollSettings GetWeaponsUISettings() { }

	[CompilerGenerated]
	public override void remove_Selected(Action<丟丑丟一万丑且丐丄> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public override void set_CanSelectPositions(bool 丞丟丟上七丗不下丐) { }

	public override void Setup(IReadOnlyList<丟丑丟一万丑且丐丄> 丒丕丛丗东丌丏丞丕, int 丏丌世丘丅丛丛上专) { }

	public void UpdateWeaponRects() { }

	private void 丆丑丒七上丞丆世丗(EndlessScrollCell 丐下丝丁丁丏丆万丁) { }

	private void 三上丅丈下与专东一(int 万丅三且丏丗丘业与) { }

	private void 丗三丒且东世三丐专(WeaponsScrollSettings 丂三上丅丛丁丂且丏) { }

}
