namespace MTAssets.EasyMeshCombiner;

public class RuntimeMeshCombiner : MonoBehaviour
{
	private class 丁上丟丄下丟丞丘丑
	{
		public GameObject 业丘下丅一一丞丄丆; //Field offset: 0x10
		public bool 下丕丅丘丒丟丞丕丏; //Field offset: 0x18
		public MeshRenderer 一丝与三丏丄丄丝三; //Field offset: 0x20
		public bool 丙万丗不丛丁丆丐丐; //Field offset: 0x28

		public 丁上丟丄下丟丞丘丑(GameObject 业丘下丅一一丞丄丆, bool 下丕丅丘丒丟丞丕丏, MeshRenderer 一丝与三丏丄丄丝三, bool 丙万丗不丛丁丆丐丐) { }

	}

	private class 七且丟东丟且丕丐上
	{
		public Transform 丂专丗丏丁丑丁东下; //Field offset: 0x10
		public MeshFilter 丒不丏丅且下不丆丒; //Field offset: 0x18
		public MeshRenderer 一丝与三丏丄丄丝三; //Field offset: 0x20
		public int 且下丗丛丑下丛丌丐; //Field offset: 0x28

		public 七且丟东丟且丕丐上(Transform 丂专丗丏丁丑丁东下, MeshFilter 丒不丏丅且下不丆丒, MeshRenderer 一丝与三丏丄丄丝三, int 且下丗丛丑下丛丌丐) { }

	}

	internal enum 丄丏七丗丕丐丌与东 : int
	{
		DisableOriginalMeshes = 0,
		DeactiveOriginalGameObjects = 1,
	}

	private class 丐万丏丂丘丅七丏丆
	{
		public GameObject 业丘下丅一一丞丄丆; //Field offset: 0x10
		public MeshFilter 丒不丏丅且下不丆丒; //Field offset: 0x18
		public MeshRenderer 一丝与三丏丄丄丝三; //Field offset: 0x20

		public 丐万丏丂丘丅七丏丆(GameObject 业丘下丅一一丞丄丆, MeshFilter 丒不丏丅且下不丆丒, MeshRenderer 一丝与三丏丄丄丝三) { }

	}

	private int 七一不丑东丟上业下; //Field offset: 0x20
	private List<丁上丟丄下丟丞丘丑> 丙丆丘丌不东一一丄; //Field offset: 0x28
	private bool 下丘万三丄丕丝上丄; //Field offset: 0x30
	[HideInInspector]
	public 丄丏七丗丕丐丌与东 afterMerge; //Field offset: 0x34
	[HideInInspector]
	public bool addMeshColliderAfter; //Field offset: 0x38
	[HideInInspector]
	public bool combineMeshesAtStartUp; //Field offset: 0x39
	[HideInInspector]
	public bool combineInChildren; //Field offset: 0x3A
	[HideInInspector]
	public bool combineInactives; //Field offset: 0x3B
	[HideInInspector]
	public bool recalculateNormals; //Field offset: 0x3C
	[HideInInspector]
	public bool recalculateTangents; //Field offset: 0x3D
	[HideInInspector]
	public List<GameObject> targetMeshes; //Field offset: 0x40
	[HideInInspector]
	public bool showDebugLogs; //Field offset: 0x48
	[HideInInspector]
	public bool garbageCollectorAfterUndo; //Field offset: 0x49
	public UnityEvent onDoneMerge; //Field offset: 0x50
	public UnityEvent onDoneUnmerge; //Field offset: 0x58

	public RuntimeMeshCombiner() { }

	public bool CombineMeshes() { }

	public bool isTargetMeshesMerged() { }

	private void Start() { }

	public bool UndoMerge() { }

	private 丐万丏丂丘丅七丏丆[] 上丌丝丛丄丘与一丝() { }

}
