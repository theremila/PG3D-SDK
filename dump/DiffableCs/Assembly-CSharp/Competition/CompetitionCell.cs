namespace Competition;

internal sealed class CompetitionCell : PGBehaviour
{
	public GameObject playerCellObject; //Field offset: 0x50
	public GameObject leagueCellObject; //Field offset: 0x58
	public GameObject updatingDataCellObject; //Field offset: 0x60
	public CompetitionPlayerCell competitionPlayerCell; //Field offset: 0x68
	public CompetitionLeagueChangeCell competitionLeagueChangeCell; //Field offset: 0x70
	public CompetitionUpdatingDataCell competitionUpdatingDataCell; //Field offset: 0x78

	public CompetitionCell() { }

	public void SetAsLeague() { }

	public void SetAsPlayer() { }

	public void SetUpdatingData() { }

	public void U_OnClick() { }

	private void 一丞丈丂丐丄丟丕丆() { }

	private void 丅与一且上丟七丘丒() { }

	[CompilerGenerated]
	internal static void 丏丅丑丆上丛且丑万(bool 不丁丒三与万丆丑专) { }

}
