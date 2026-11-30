namespace UnityEngine.SceneManagement;

public struct LoadSceneParameters
{
	[SerializeField]
	private LoadSceneMode m_LoadSceneMode; //Field offset: 0x0
	[SerializeField]
	private LocalPhysicsMode m_LocalPhysicsMode; //Field offset: 0x4

	public LoadSceneMode loadSceneMode
	{
		 get { } //Length: 5
	}

	public LoadSceneParameters(LoadSceneMode mode) { }

	public LoadSceneMode get_loadSceneMode() { }

}
