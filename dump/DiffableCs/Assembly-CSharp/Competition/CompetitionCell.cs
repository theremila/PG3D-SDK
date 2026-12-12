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

	private void 丒丒丄丆世丂专丂丆() { }

	[CompilerGenerated]
	internal static void 丛下丟丐丘且万上业(bool 一东丏不丗下丛专世) { }

	private void 丞丘丟一一与三丟万() { }

}
