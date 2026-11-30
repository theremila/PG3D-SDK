//Type is in global namespace

internal class PoolManager : MonoBehaviour
{
	public class PoolEntry
	{
		public string poolName; //Field offset: 0x10
		public GameObject weakPrefab; //Field offset: 0x18
		public GameObject strongPrefab; //Field offset: 0x20
		public int count; //Field offset: 0x28
		public bool reusable; //Field offset: 0x2C

		public PoolEntry() { }

	}

	public class 一丁上丟丈上下丈与
	{
		public GameObject 上且不丌万丒丛一丆; //Field offset: 0x10
		public bool 万万业七东丈丙丙专; //Field offset: 0x18
		public bool 丄丘不上丅丄丅丐三; //Field offset: 0x19
		public int 下三下与不一专三东; //Field offset: 0x1C

		public 一丁上丟丈上下丈与() { }

	}

	internal static PoolManager 下万丝丛业丁一丕丁; //Field offset: 0x0
	[SerializeField]
	private List<PoolEntry> records; //Field offset: 0x20
	private Dictionary<String, List`1<一丁上丟丈上下丈与>> 丘丗丘丅丛丂丕专下; //Field offset: 0x28
	private bool 万丆丒丁丒丗丞丞丏; //Field offset: 0x30

	public PoolManager() { }

	private void Awake() { }

	private void OnDestroy() { }

	internal void 一丞世丑丛世三丄三(string 丄世丑丁东丅丐丐且, GameObject 上且不丌万丒丛一丆) { }

	internal GameObject 丂丅万下丆丕东丛丝(string 丄世丑丁东丅丐丐且, Transform 丑丌且丕丁丈丘不不) { }

	internal T 丂丅万下丆丕东丛丝(string 丄世丑丁东丅丐丐且, Transform 丑丌且丕丁丈丘不不) { }

	private 一丁上丟丈上下丈与 丐东东丑丛丟业丈且(string 丄世丑丁东丅丐丐且) { }

	internal List<一丁上丟丈上下丈与> 丒东下万丁不上丏丈(string 丄世丑丁东丅丐丐且) { }

	private void 丗丁丞丛丝丒丙丟丄() { }

	private void 丙丆丏丒七丂丒丁丈(ref Dictionary<String, List`1<一丁上丟丈上下丈与>>& 丏业丙丕丑丐丙下丕, ref List<PoolEntry>& 不丝世丐丆丆下东七) { }

}
