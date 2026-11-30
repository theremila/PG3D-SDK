namespace UsingTheirs.RemoteInspector;

[RequireComponent(typeof(ServerHttpJsonPost))]
public class ServerRemoteInspector : MonoBehaviour
{
	private static ServerRemoteInspector _instance; //Field offset: 0x0
	private ServerHttpJsonPost httpServer; //Field offset: 0x20
	public RefreshHierarchyRes lastRefreshHierarchyRes; //Field offset: 0x28
	public RefreshGameObjectRes lastRefreshGameObjectRes; //Field offset: 0x30

	public ServerRemoteInspector() { }

	private void Awake() { }

	private int HandlerConnectionTest(string jsonRequest, ref Byte[] outBuf) { }

	private void OnDestroy() { }

	private void Start() { }

}
