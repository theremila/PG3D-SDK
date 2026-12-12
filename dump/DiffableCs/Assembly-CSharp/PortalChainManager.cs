//Type is in global namespace

internal class PortalChainManager : MonoBehaviour
{
	public enum 丄一丅且世丅丞丙七 : int
	{
		DefaultPortal = 0,
		LikeInPortal2 = 1,
		RubyPortal = 2,
	}

	internal static PortalChainManager 上业三三专丝世业世; //Field offset: 0x0
	private Dictionary<丄一丅且世丅丞丙七, List`1<Portal>> 丁丝专东世七丄丕丘; //Field offset: 0x20
	private Dictionary<Int32, Dictionary`2<丄一丅且世丅丞丙七, List`1<Portal>>> 下下下三丞不且丈万; //Field offset: 0x28
	internal int 丂业丟东丗且丁丅三; //Field offset: 0x30
	private int 丈丏与七下业丙丑丞; //Field offset: 0x34
	public float radiusImpulse; //Field offset: 0x38
	public float impulceForce; //Field offset: 0x3C

	private int 世丝丟丒万不丗东丌
	{
		private get { } //Length: 29
	}

	public PortalChainManager() { }

	private void Awake() { }

	public void InstantiateMyPlayerPortals(丄一丅且世丅丞丙七 丕丒丆丙丕丏丒丕丌) { }

	private void OnDestroy() { }

	public void SetEnemyPortal(int 世丏丏不一丘万下丛, int 业专丘七丂不丝丅专, Vector3 上丁丄东专丅丂丏下, Quaternion 丆丗世世丟与一丁下, 丄一丅且世丅丞丙七 丕丒丆丙丕丏丒丕丌 = 0, bool 三不万与丁丆丁三丆 = false) { }

	public void TrySetPortal(丄一丅且世丅丞丙七 丕丒丆丙丕丏丒丕丌, Vector3 上丁丄东专丅丂丏下, Vector3 丒丐丈丒丛专丙丘不, GameObject 丘丁七下且丆丝丁丛, Vector3 丂丐丗七丗丁专丂一, Gradient 万丗与东丏丞世丛一, Rocket 丐丒不上东丁丈上丁) { }

	public void UnsetEnemyPortal(int 世丏丏不一丘万下丛, int 业专丘七丂不丝丅专, 丄一丅且世丅丞丙七 丕丒丆丙丕丏丒丕丌) { }

	internal bool 丆丞业一三丛一丌七(Vector3 丄丑一业专丌专丆丙, Vector3 丟丝专丑与丑丐万丌, float 丘丈与丕丆丑丆下丌) { }

	private bool 上丏丏丙丙丞专世丄(Vector3 上丁丄东专丅丂丏下, Vector3 丒丐丈丒丛专丙丘不, GameObject 丘丁七下且丆丝丁丛, Vector3 丂丐丗七丗丁专丂一) { }

	private int 丐世万丟丄丑丁丗七() { }

	private List<Portal> 业丕且丑丝丅丐丌丌(丄一丅且世丅丞丙七 丕丒丆丙丕丏丒丕丌, bool 下丟丞万丒丘丏丞丏) { }

}
