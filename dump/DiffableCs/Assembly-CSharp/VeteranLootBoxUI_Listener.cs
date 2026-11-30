//Type is in global namespace

internal sealed class VeteranLootBoxUI_Listener : LootBoxUI_Listener
{
	public enum 与丝世丏丂丝丈丌丗 : int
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
	private 与丝世丏丂丝丈丌丗 丐上专丗丙世三丕上; //Field offset: 0x10C

	public VeteranLootBoxUI_Listener() { }

	private void 丆一下丂且世丂丞丗() { }

	private 与丝世丏丂丝丈丌丗 三丂丛丒丂丑丏东三() { }

	protected virtual void 三丆丅专东丅丄专丌() { }

	private void 三丌专且丝丁专丕丘() { }

	protected virtual void 上世且丘丗丈丈丟丆() { }

	private void 不东与世丅专丞东丟() { }

	protected virtual void 丐丌丙不丄下丄丟丈() { }

	private void 专一丘丙丞丘丕丝丝() { }

	private void 业丌上丗世丈业丕不() { }

}
