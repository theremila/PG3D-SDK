//Type is in global namespace

[RequireComponent(typeof(GuiApplyersGroup))]
internal sealed class GuiApplyersGroupActivator : PGBehaviour
{
	internal enum 丒七丕丛不丄三下丌 : int
	{
		None = 0,
		OnStart = 1,
		OnEnable = 2,
	}

	public 丒七丕丛不丄三下丌 selfSetupTrigger; //Field offset: 0x50
	public 丘丆与丁丅下丟丂且 category; //Field offset: 0x54
	private GuiApplyersGroup 丕三丞丙丕三丙丛世; //Field offset: 0x58

	public GuiApplyersGroup 丏万丆一丒专上丝与
	{
		 get { } //Length: 141
	}

	public GuiApplyersGroupActivator() { }

	public bool CanSetup() { }

	public GuiApplyersGroup get_ApplyersGroup() { }

	private void OnEnable() { }

	private void Start() { }

}
