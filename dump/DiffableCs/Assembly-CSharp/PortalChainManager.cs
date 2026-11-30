//Type is in global namespace

internal class PortalChainManager : MonoBehaviour
{
	public enum 上丄丏世丅丗丞丆丞 : int
	{
		DefaultPortal = 0,
		LikeInPortal2 = 1,
		RubyPortal = 2,
	}

	internal static PortalChainManager 下万丝丛业丁一丕丁; //Field offset: 0x0
	private Dictionary<上丄丏世丅丗丞丆丞, List`1<Portal>> 丌业丌一七世丌东丏; //Field offset: 0x20
	private Dictionary<Int32, Dictionary`2<上丄丏世丅丗丞丆丞, List`1<Portal>>> 丘丈万世万七七上丅; //Field offset: 0x28
	internal int 三丛丄丝丆业丞丆丌; //Field offset: 0x30
	private int 丝丈七丈丆丏丗三三; //Field offset: 0x34
	public float radiusImpulse; //Field offset: 0x38
	public float impulceForce; //Field offset: 0x3C

	private int 专丛下与三万丝丙丗
	{
		private get { } //Length: 29
	}

	public PortalChainManager() { }

	private void Awake() { }

	public void InstantiateMyPlayerPortals(上丄丏世丅丗丞丆丞 东上一丝不丌世且三) { }

	private void OnDestroy() { }

	public void SetEnemyPortal(int 一与不丞丐下丌上丌, int 且丝东万丘丛丞上专, Vector3 三三丟丝丕丝上丕专, Quaternion 丞与丘丈丈丗丌丟丑, 上丄丏世丅丗丞丆丞 东上一丝不丌世且三 = 0, bool 世七丗且丕丑丞丐不 = false) { }

	public void TrySetPortal(上丄丏世丅丗丞丆丞 东上一丝不丌世且三, Vector3 三三丟丝丕丝上丕专, Vector3 丌丘七丞丐丝丟丛世, GameObject 七丙业专丗东丗业三, Vector3 丘上丌万三丛丛一且, Gradient 丏丂丕七不丛丅上丙, Rocket 丕且丕丞丝上丙丘丅) { }

	public void UnsetEnemyPortal(int 一与不丞丐下丌上丌, int 且丝东万丘丛丞上专, 上丄丏世丅丗丞丆丞 东上一丝不丌世且三) { }

	private int 丅丑世丂且业上丅万() { }

	private bool 与且丛丙丟不不丛业(Vector3 三三丟丝丕丝上丕专, Vector3 丌丘七丞丐丝丟丛世, GameObject 七丙业专丗东丗业三, Vector3 丘上丌万三丛丛一且) { }

	private List<Portal> 世丘专业丁丑世业一(上丄丏世丅丗丞丆丞 东上一丝不丌世且三, bool 且丞下丂丂丁丕丝业) { }

	internal bool 丝丒丗丛一丕丂丂丛(Vector3 丑不丟七三丌丁东业, Vector3 丒丙丈下丐上丐丘丌, float 丆丙一世下丛丛丐丘) { }

}
