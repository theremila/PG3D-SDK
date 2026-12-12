//Type is in global namespace

public class WorldTextForMap : MonoBehaviour
{
	[SerializeField]
	private string text; //Field offset: 0x20
	[SerializeField]
	private string localizatioKey; //Field offset: 0x28
	[HideInInspector]
	public UILabel miniMapLabel; //Field offset: 0x30
	[HideInInspector]
	public UILabel worldMapLabel; //Field offset: 0x38

	public string 世下且丘业不丂丗丆
	{
		 get { } //Length: 120
	}

	public WorldTextForMap() { }

	public string get_Text() { }

}
