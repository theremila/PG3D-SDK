//Type is in global namespace

public sealed class StoreInfoInCompetition : PGBehaviour
{
	[SerializeField]
	private WidgetLayout _widgetLayout; //Field offset: 0x50
	[SerializeField]
	private UILabel _currencyCompetitionTier1Count; //Field offset: 0x58
	[SerializeField]
	private UILabel _currencyCompetitionTier2Count; //Field offset: 0x60

	public StoreInfoInCompetition() { }

	public void UpdateView() { }

}
