namespace PGCompany.Armory.UI.CollectionViews;

internal class ArmoryGridCollectionView : PGBehaviour, 丂专丒上业丛丄丙丄
{
	[CompilerGenerated]
	private Action<丌丗丝丏上下下与丕> 一丑七丕丂丅不丕丆; //Field offset: 0x50
	[SerializeField]
	private UIWidget _gridHolder; //Field offset: 0x58
	[SerializeField]
	private EndlessScroll _gridScroll; //Field offset: 0x60
	[SerializeField]
	private List<WeaponsScrollSettings> weaponsScrollSettings; //Field offset: 0x68
	[SerializeField]
	private List<WeaponSetsScrollSettings> weaponSetsScrollSettings; //Field offset: 0x70
	private IReadOnlyList<丌丗丝丏上下下与丕> 与丒不一且丙七丒东; //Field offset: 0x78
	private 丌丗丝丏上下下与丕 且东丕丗三世丁一下; //Field offset: 0x80
	[CompilerGenerated]
	private bool <丛世专丟丕业七丙丒>k__BackingField; //Field offset: 0x88
	private WeaponsScrollSettings 七业东丛丞丁万三丟; //Field offset: 0x90
	private WeaponsScrollSettings 丏上丏丘丒下丕丂丞; //Field offset: 0x98
	[SerializeField]
	public List<UIRect> weaponRectsToUpdate; //Field offset: 0xA0

	public override event Action<丌丗丝丏上下下与丕> 一丑七丕丂丅不丕丆
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override bool 七丕丛丗丐与丒丅丘
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public ArmoryGridCollectionView() { }

	[CompilerGenerated]
	public override void add_Selected(Action<丌丗丝丏上下下与丕> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public override bool get_CanSelectPositions() { }

	public WeaponsScrollSettings GetWeaponsUISettings() { }

	[CompilerGenerated]
	public override void remove_Selected(Action<丌丗丝丏上下下与丕> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public override void set_CanSelectPositions(bool 丞丟丙丅下万丒丙七) { }

	public override void Setup(IReadOnlyList<丌丗丝丏上下下与丕> 丗不三丕丑七丛丘一, int 丟专丁下丅丌业专下) { }

	public void UpdateWeaponRects() { }

	private void 丄丗丌丌七丈不一丆(int 世丂东上一三丈与不) { }

	private void 丌丟丏丏丄丕一三世(EndlessScrollCell 丗丞丏与万业丘专业) { }

	private void 丞丙下丐上丁世万业(WeaponsScrollSettings 丘上世丟万且丙丝万) { }

}
