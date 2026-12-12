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

	public class 与下丅与丏三丐不丅
	{
		public GameObject 丂丄丝丂业一丝丆丟; //Field offset: 0x10
		public bool 丆丟三丌上三不下一; //Field offset: 0x18
		public bool 与丙丒与三丆七丕丌; //Field offset: 0x19
		public int 丆丛丏丕丅丟丞丘世; //Field offset: 0x1C

		public 与下丅与丏三丐不丅() { }

	}

	internal static PoolManager 上业三三专丝世业世; //Field offset: 0x0
	[SerializeField]
	private List<PoolEntry> records; //Field offset: 0x20
	private Dictionary<String, List`1<与下丅与丏三丐不丅>> 丁专丅上丝东东丑丏; //Field offset: 0x28
	private bool 丕丌丒丁专丁丕一丕; //Field offset: 0x30

	public PoolManager() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void 一丑丝丝丄且丄丞丑(ref Dictionary<String, List`1<与下丅与丏三丐不丅>>& 丄世与世且万丞丘丕, ref List<PoolEntry>& 万丈七三与且业丌丛) { }

	private 与下丅与丏三丐不丅 丁专业丅丄丗丛七不(string 丗一丅七专且丐丅丅) { }

	private void 七世丄三丙下丁丄业() { }

	internal GameObject 万丟丑丙丒丌世且不(string 丗一丅七专且丐丅丅, Transform 世丞丟一下丕丕丌丏) { }

	internal T 万丟丑丙丒丌世且不(string 丗一丅七专且丐丅丅, Transform 世丞丟一下丕丕丌丏) { }

	internal List<与下丅与丏三丐不丅> 丑东丕丁世丞下丛丞(string 丗一丅七专且丐丅丅) { }

	internal void 业丆七丁业不丞七丟(string 丗一丅七专且丐丅丅, GameObject 丂丄丝丂业一丝丆丟) { }

}
