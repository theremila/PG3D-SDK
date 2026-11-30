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

	public static bool 一丗且丟丗且丁丌丕(string 丐下丄丆丏世丁一一) { }

	public static Color 与与万不丏丗丘丏东(string 丐下丄丆丏世丁一一) { }

	private static void 丛丄丅丟丅丘丛世与() { }

}
