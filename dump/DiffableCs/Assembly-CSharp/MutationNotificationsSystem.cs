//Type is in global namespace

internal sealed class MutationNotificationsSystem : PGBehaviour
{
	[SerializeField]
	private GameObject redState; //Field offset: 0x50
	[SerializeField]
	private GameObject messageYouAreAMutant; //Field offset: 0x58
	[SerializeField]
	private GameObject messageYouAreASurvival; //Field offset: 0x60
	[SerializeField]
	private GameObject messageNowYouAreAMutant; //Field offset: 0x68
	[SerializeField]
	private GameObject messageNameBecameAMutant; //Field offset: 0x70
	[SerializeField]
	private GameObject messageSoonBecameAMutant; //Field offset: 0x78
	[SerializeField]
	private GameObject messageVictoryOfTheSurvivors; //Field offset: 0x80
	[SerializeField]
	private GameObject greenState; //Field offset: 0x88
	[SerializeField]
	private GameObject messageYouSurvived; //Field offset: 0x90
	[SerializeField]
	private GameObject messageSurvivorsAreDead; //Field offset: 0x98
	[SerializeField]
	private UILabel timeToMutationLabel; //Field offset: 0xA0
	[SerializeField]
	private UILabel[] becameAMutantNickLabels; //Field offset: 0xA8
	private double 丆丟东丕丝丂丒与丞; //Field offset: 0xB0
	private List<String> 丛与业丘丟下丝丞丁; //Field offset: 0xB8

	public MutationNotificationsSystem() { }

	public void AddTimeToHideMessage(double 丑世万丝与上七丗丗) { }

	public void HideAllMessages() { }

	public void HideMessageSoonBecameAMutant() { }

	public void ShowMessageNameBecameAMutant(string 丛与丞丟东丕一丌丑) { }

	public void ShowMessageNowYouAreAMutant() { }

	public void ShowMessageSoonBecameAMutant() { }

	public void ShowMessageSurvivorsAreDead() { }

	public void ShowMessageVictoryOfTheSurvivors() { }

	public void ShowMessageYouAreAMutant() { }

	public void ShowMessageYouAreASurvival() { }

	public void ShowMessageYouSurvived() { }

	private void Update() { }

}
