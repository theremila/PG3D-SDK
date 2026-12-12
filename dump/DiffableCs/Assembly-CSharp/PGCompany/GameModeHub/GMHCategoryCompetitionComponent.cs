namespace PGCompany.GameModeHub;

internal sealed class GMHCategoryCompetitionComponent : ViewComponentGMHEntityBase
{
	[SerializeField]
	private TimerUI endTimer; //Field offset: 0x58
	[SerializeField]
	private UIBasicSprite currentLeagueTexture; //Field offset: 0x60
	[SerializeField]
	private UILabel placeLabel; //Field offset: 0x68
	[SerializeField]
	private UILabel scoreLabel; //Field offset: 0x70
	[SerializeField]
	private List<WidgetLayout> layouts; //Field offset: 0x78
	[SerializeField]
	private UILabel registrationClosedMessage; //Field offset: 0x80
	[SerializeField]
	private GameObject enabledState; //Field offset: 0x88
	[SerializeField]
	private GameObject registrationClosedState; //Field offset: 0x90
	[SerializeField]
	private GameObject disabledState; //Field offset: 0x98
	[SerializeField]
	private GameObject disableIfLockedByXP; //Field offset: 0xA0

	public GMHCategoryCompetitionComponent() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public virtual void Setup(万丌丘丂三与丒不丂 丂丑三下万三世丟世) { }

	private void 丒丁万丄与丕一专丆() { }

}
