namespace PGCompany.ABTests;

public class ABTestObjectActivator : PGBehaviour
{
	[SerializeField]
	private bool _enableIfCohortA; //Field offset: 0x50
	[SerializeField]
	private bool _enableIfCohortB; //Field offset: 0x51
	[SerializeField]
	private bool _enableIfCohortC; //Field offset: 0x52
	[SerializeField]
	private List<GameObject> _objectsToEnable; //Field offset: 0x58
	[SerializeField]
	private string _testName; //Field offset: 0x60

	public ABTestObjectActivator() { }

	private void OnDisable() { }

	private void OnEnable() { }

}
