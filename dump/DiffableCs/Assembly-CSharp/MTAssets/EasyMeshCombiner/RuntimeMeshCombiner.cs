namespace MTAssets.EasyMeshCombiner;

public class RuntimeMeshCombiner : MonoBehaviour
{
	private class 与丞丟丐丌丈丏上且
	{
		public GameObject 东丞丞丛世丞不丑丌; //Field offset: 0x10
		public MeshFilter 丘丑一丌上上业且上; //Field offset: 0x18
		public MeshRenderer 丏且下丐丌万丐世东; //Field offset: 0x20

		public 与丞丟丐丌丈丏上且(GameObject 东丞丞丛世丞不丑丌, MeshFilter 丘丑一丌上上业且上, MeshRenderer 丏且下丐丌万丐世东) { }

	}

	private class 世丕丂上下上不不万
	{
		public Transform 丑丛万专丌丙丘世丂; //Field offset: 0x10
		public MeshFilter 丘丑一丌上上业且上; //Field offset: 0x18
		public MeshRenderer 丏且下丐丌万丐世东; //Field offset: 0x20
		public int 东丁业且世三丄万丈; //Field offset: 0x28

		public 世丕丂上下上不不万(Transform 丑丛万专丌丙丘世丂, MeshFilter 丘丑一丌上上业且上, MeshRenderer 丏且下丐丌万丐世东, int 东丁业且世三丄万丈) { }

	}

	internal enum 东丙三不丈专业丂丞 : int
	{
		DisableOriginalMeshes = 0,
		DeactiveOriginalGameObjects = 1,
	}

	private class 丝不世丄丁丆东丈丒
	{
		public GameObject 东丞丞丛世丞不丑丌; //Field offset: 0x10
		public bool 丏世丈三丆丙三丟丛; //Field offset: 0x18
		public MeshRenderer 丏且下丐丌万丐世东; //Field offset: 0x20
		public bool 丂丅世丈丒上丂七丄; //Field offset: 0x28

		public 丝不世丄丁丆东丈丒(GameObject 东丞丞丛世丞不丑丌, bool 丏世丈三丆丙三丟丛, MeshRenderer 丏且下丐丌万丐世东, bool 丂丅世丈丒上丂七丄) { }

	}

	private int 丌丌丝丗丂上丞且丒; //Field offset: 0x20
	private List<丝不世丄丁丆东丈丒> 业丗丐丘下且丟丐丗; //Field offset: 0x28
	private bool 世三专且丒一三万不; //Field offset: 0x30
	[HideInInspector]
	public 东丙三不丈专业丂丞 afterMerge; //Field offset: 0x34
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

	private 与丞丟丐丌丈丏上且[] 一七丙不丈丞东不东() { }

}
