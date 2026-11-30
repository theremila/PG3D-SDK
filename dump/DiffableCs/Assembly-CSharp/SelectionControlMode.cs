//Type is in global namespace

internal sealed class SelectionControlMode : PGBehaviour
{
	public static SelectionControlMode Instance; //Field offset: 0x0
	[SerializeField]
	private UIGrid switchersGrid; //Field offset: 0x50
	[SerializeField]
	private UIControlLayoutStyleSwitcher simpleSwitcher; //Field offset: 0x58
	[SerializeField]
	private UIControlLayoutStyleSwitcher advancedSwitcher; //Field offset: 0x60
	[SerializeField]
	private GameObject onlyAdvancedHeader; //Field offset: 0x68
	[SerializeField]
	private GameObject onlyAdvancedDescription; //Field offset: 0x70
	[SerializeField]
	private GameObject onlyAdvancedResumeButton; //Field offset: 0x78
	[SerializeField]
	private GameObject onlyAdvancedModeInfo; //Field offset: 0x80
	[SerializeField]
	private GameObject simpleAndAdvancedHeader; //Field offset: 0x88
	[SerializeField]
	private GameObject simpleAndAdvancedDescription; //Field offset: 0x90
	[SerializeField]
	private GameObject simpleAndAdvancedSelectButton; //Field offset: 0x98
	[SerializeField]
	private UITweener alphaTween; //Field offset: 0xA0
	[SerializeField]
	private GameObject shootIconAdvanced; //Field offset: 0xA8
	[SerializeField]
	private GameObject hintAdvanced; //Field offset: 0xB0
	[SerializeField]
	private GameObject advancedCheckBox; //Field offset: 0xB8
	[SerializeField]
	private GameObject advancedExtraLabel; //Field offset: 0xC0

	public static bool 丂专丘丐一丑且丛丂
	{
		 get { } //Length: 161
	}

	public SelectionControlMode() { }

	private void Awake() { }

	public static bool get_IsShowing() { }

	public void ResetGrid() { }

	public void SelectBtn() { }

	public void SetAdvanced() { }

	public void SetAdvancedActive(bool 丈丞丗丞丞丂世丆丒) { }

	public void SetOnlyAdvancedStyle() { }

	public void SetSimple() { }

	public void SetSimpleActive(bool 丈丞丗丞丞丂世丆丒) { }

	public void SetSimpleAndAdvancedStyle() { }

}
