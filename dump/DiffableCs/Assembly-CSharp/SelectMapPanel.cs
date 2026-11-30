//Type is in global namespace

public sealed class SelectMapPanel : MonoBehaviour
{
	[SerializeField]
	internal MapPreviewController mapPreview; //Field offset: 0x20
	public ButtonHandler squadButton; //Field offset: 0x28
	public LockerSquadButton squadLocker; //Field offset: 0x30

	public SelectMapPanel() { }

}
