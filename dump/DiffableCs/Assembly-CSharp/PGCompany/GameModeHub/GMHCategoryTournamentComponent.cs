namespace PGCompany.GameModeHub;

internal sealed class GMHCategoryTournamentComponent : ViewComponentGMHEntityBase
{
	public enum 与丗且万与丅丆丙世 : int
	{
		ActiveFirstEnter = 0,
		ActiveDefault = 1,
		ActiveCollectReward = 2,
		EndedCollectReward = 3,
	}

	[SerializeField]
	private GameObject enabledState; //Field offset: 0x58
	[SerializeField]
	private GameObject disableIfLockedByXP; //Field offset: 0x60
	[SerializeField]
	private List<GameObject> state_Active_FirstEnter; //Field offset: 0x68
	[SerializeField]
	private List<GameObject> state_Active_Default; //Field offset: 0x70
	[SerializeField]
	private List<GameObject> state_Active_CollectReward; //Field offset: 0x78
	[SerializeField]
	private List<GameObject> state_Ended_CollectReward; //Field offset: 0x80
	[SerializeField]
	private UILabel seasonLabel; //Field offset: 0x88
	[SerializeField]
	private UILabel titleLabel; //Field offset: 0x90
	[SerializeField]
	private TimerUI untilEndTimerUI; //Field offset: 0x98
	[SerializeField]
	private UILabel placeLabel; //Field offset: 0xA0
	[SerializeField]
	private GameObject toTopContainer; //Field offset: 0xA8
	[SerializeField]
	private UILabel toTopLabel; //Field offset: 0xB0
	private 上下丏丁且丏且丆丅 丂与丏丙东丈一丛丗; //Field offset: 0xB8

	public GMHCategoryTournamentComponent() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public virtual void Setup(万丌丘丂三与丒不丂 丂丑三下万三世丟世) { }

	private void 一丏世世丏与丆丒上(丅一下三三三丈丄丝 丐丂丑丁且上一三丟) { }

	private void 七丛丁丒丛与丅丏万() { }

	private void 丄丗丌且世丘丝丗丈() { }

	private void 丐丂丕丟丑丘丕东丈() { }

	private void 丒丁万丄与丕一专丆() { }

	internal static 与丗且万与丅丆丙世 丒丈丏丕一丏业丆且(bool 下丄丁业丞丁业与专, bool 业丞业丈丄丈丆七丗, bool 万万丄世丙丙丅丁丗, bool 世丏一不三七且三万) { }

	private void 世丑七丟与业丞下不() { }

	[CompilerGenerated]
	private void 丞与丝丆丑丐丞与世() { }

}
