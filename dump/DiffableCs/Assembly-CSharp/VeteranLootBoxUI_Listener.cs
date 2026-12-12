//Type is in global namespace

internal sealed class VeteranLootBoxUI_Listener : LootBoxUI_Listener
{
	public enum 丂世丈丆丏万七下丈 : int
	{
		None = 0,
		CanOpen = 1,
		CantOpen = 2,
		Unavailable = 3,
	}

	[SerializeField]
	private List<GameObject> mainGui; //Field offset: 0xD0
	[SerializeField]
	private GameObject openButton; //Field offset: 0xD8
	[SerializeField]
	private GameObject backButton; //Field offset: 0xE0
	[SerializeField]
	private GameObject _progressRoadContainer; //Field offset: 0xE8
	[SerializeField]
	private GameObject State_CanOpen; //Field offset: 0xF0
	[SerializeField]
	private GameObject State_CantOpen; //Field offset: 0xF8
	[SerializeField]
	private GameObject State_Unavailable; //Field offset: 0x100
	[SerializeField]
	private float universalWindowShowDelay; //Field offset: 0x108
	private 丂世丈丆丏万七下丈 世丗丒下东丏下一三; //Field offset: 0x10C

	public VeteranLootBoxUI_Listener() { }

	private void 一丆丑与业丄丒丙丞() { }

	protected virtual void 与丞不丙丂不东七业() { }

	private void 丑丂丅丐七下丈丕丁() { }

	private void 丑且上丗下一丅丐丁() { }

	protected virtual void 丕丂一下业丘丙丈七() { }

	private void 世七丘丅丐丒一丕三() { }

	private 丂世丈丆丏万七下丈 世七东丟七丈丁世东() { }

	protected virtual void 东一丕东丑丌丒三丌() { }

	private void 丟丛东丅专丌丆与丄() { }

}
