namespace UnityEngine.SceneManagement;

[NativeHeader("Runtime/Export/SceneManager/Scene.bindings.h")]
public struct Scene
{
	[HideInInspector]
	[SerializeField]
	private SceneHandle m_Handle; //Field offset: 0x0

	public int buildIndex
	{
		 get { } //Length: 53
	}

	internal string guid
	{
		internal get { } //Length: 11
	}

	public SceneHandle handle
	{
		 get { } //Length: 5
	}

	public bool isLoaded
	{
		 get { } //Length: 53
	}

	public string name
	{
		 get { } //Length: 11
	}

	public string path
	{
		 get { } //Length: 11
	}

	public int rootCount
	{
		 get { } //Length: 53
	}

	public virtual bool Equals(object other) { }

	public int get_buildIndex() { }

	internal string get_guid() { }

	public SceneHandle get_handle() { }

	public bool get_isLoaded() { }

	public string get_name() { }

	public string get_path() { }

	public int get_rootCount() { }

	[StaticAccessor("SceneBindings", StaticAccessorType::DoubleColon (2))]
	private static int GetBuildIndexInternal(SceneHandle sceneHandle) { }

	private static int GetBuildIndexInternal_Injected(in SceneHandle sceneHandle) { }

	[StaticAccessor("SceneBindings", StaticAccessorType::DoubleColon (2))]
	private static string GetGUIDInternal(SceneHandle sceneHandle) { }

	private static void GetGUIDInternal_Injected(in SceneHandle sceneHandle, out ManagedSpanWrapper ret) { }

	public virtual int GetHashCode() { }

	[StaticAccessor("SceneBindings", StaticAccessorType::DoubleColon (2))]
	private static bool GetIsLoadedInternal(SceneHandle sceneHandle) { }

	private static bool GetIsLoadedInternal_Injected(in SceneHandle sceneHandle) { }

	[StaticAccessor("SceneBindings", StaticAccessorType::DoubleColon (2))]
	private static string GetNameInternal(SceneHandle sceneHandle) { }

	private static void GetNameInternal_Injected(in SceneHandle sceneHandle, out ManagedSpanWrapper ret) { }

	[StaticAccessor("SceneBindings", StaticAccessorType::DoubleColon (2))]
	private static string GetPathInternal(SceneHandle sceneHandle) { }

	private static void GetPathInternal_Injected(in SceneHandle sceneHandle, out ManagedSpanWrapper ret) { }

	[StaticAccessor("SceneBindings", StaticAccessorType::DoubleColon (2))]
	private static int GetRootCountInternal(SceneHandle sceneHandle) { }

	private static int GetRootCountInternal_Injected(in SceneHandle sceneHandle) { }

	public void GetRootGameObjects(List<GameObject> rootGameObjects) { }

	public GameObject[] GetRootGameObjects() { }

	[StaticAccessor("SceneBindings", StaticAccessorType::DoubleColon (2))]
	private static void GetRootGameObjectsInternal(SceneHandle sceneHandle, object resultRootList) { }

	private static void GetRootGameObjectsInternal_Injected(in SceneHandle sceneHandle, object resultRootList) { }

	public bool IsValid() { }

	[StaticAccessor("SceneBindings", StaticAccessorType::DoubleColon (2))]
	private static bool IsValidInternal(SceneHandle sceneHandle) { }

	private static bool IsValidInternal_Injected(in SceneHandle sceneHandle) { }

	public static bool op_Equality(Scene lhs, Scene rhs) { }

}
