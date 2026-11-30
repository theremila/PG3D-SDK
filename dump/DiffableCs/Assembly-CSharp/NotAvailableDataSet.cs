//Type is in global namespace

[CreateAssetMenu(fileName = "NotAvailableDataSet", menuName = "Rilisoft/SO/NotAvailableDataSet")]
public class NotAvailableDataSet : ScriptableObject
{
	public List<NotAvailableData> notAvailableData; //Field offset: 0x18
	public Texture2D fallbackSprite; //Field offset: 0x20

	public NotAvailableDataSet() { }

}
