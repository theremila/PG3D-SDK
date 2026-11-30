//Type is in global namespace

internal sealed class CreateAccountWithConsent : MonoBehaviour
{
	[SerializeField]
	private GameObject activeButton; //Field offset: 0x20
	[SerializeField]
	private GameObject inactiveButton; //Field offset: 0x28
	[SerializeField]
	private UIToggle targetingToggle; //Field offset: 0x30
	[SerializeField]
	private UIToggle privacyToggle; //Field offset: 0x38
	[SerializeField]
	private UIToggle ageToggle; //Field offset: 0x40

	public CreateAccountWithConsent() { }

	private void OnEnable() { }

	public void OnPrivacyCheckboxChanged() { }

	public void OnTargetingCheckboxChanged() { }

	private void 丁一丕丅丐专七丙丒() { }

}
