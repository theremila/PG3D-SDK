//Type is in global namespace

public class FriendsInfoBoxController : MonoBehaviour
{
	private enum 丞且一丛三丑丞丞丘 : int
	{
		infoWindow = 0,
		processDataWindow = 1,
		blockClick = 2,
		None = 3,
	}

	private 丞且一丛三丑丞丞丘 业丐丐丂丈丟丌东东; //Field offset: 0x20
	public UIWidget background; //Field offset: 0x28
	[Header("Info box")]
	public UIWidget infoBoxContainer; //Field offset: 0x30
	public UILabel infoBoxLabel; //Field offset: 0x38
	[Header("Processing data box")]
	public UIWidget processindDataBoxContainer; //Field offset: 0x40
	public UILabel processingDataBoxLabel; //Field offset: 0x48

	public FriendsInfoBoxController() { }

	public void Hide() { }

	public void OnClickExitButton() { }

	private void OnDestroy() { }

	public void SetBlockClickState() { }

	public void ShowInfoBox(string 三上上丒东丘丝一丅) { }

	public void ShowProcessingDataBox() { }

	private void Start() { }

	private void 丞丂丗且东丈上丑丘() { }

}
