namespace PGCompany.Samustai.Menu;

[DisallowMultipleComponent]
public class SettingsTabsSwitcher : MonoBehaviour
{
	[SerializeField]
	private WidgetLayout _widgetLayout; //Field offset: 0x20
	[SerializeField]
	private GameObject[] _tabsToDisable; //Field offset: 0x28
	[SerializeField]
	private GameObject[] _tabsToEnable; //Field offset: 0x30
	[SerializeField]
	private GameObject[] _tabsToDisableMobile; //Field offset: 0x38
	[SerializeField]
	private GameObject[] _tabsToEnableMobile; //Field offset: 0x40

	public SettingsTabsSwitcher() { }

	private void OnEnable() { }

}
