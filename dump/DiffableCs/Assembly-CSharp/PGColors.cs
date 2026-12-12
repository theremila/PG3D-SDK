//Type is in global namespace

[CreateAssetMenu(fileName = "PGColors", menuName = "PGColors", order = 4)]
public class PGColors : ScriptableObject
{
	private static PGColors _instance; //Field offset: 0x0
	[SerializeField]
	public List<ColorPreset> colorsList; //Field offset: 0x18
	private Dictionary<String, Color> colorsDictionary; //Field offset: 0x20

	public static PGColors instance
	{
		 get { } //Length: 246
	}

	public PGColors() { }

	public static PGColors get_instance() { }

	private static void 一丐丁丄丌丑丞丐不() { }

	public static Color 一丘丁丝丗不丅丟丙(string 丞七专万丞丐一三丒) { }

	public static bool 丂丝业丁丝丞丌上丗(string 丞七专万丞丐一三丒) { }

}
