namespace Xsolla.Core;

internal class MainThreadExecutor : MonoBehaviour
{
	private static MainThreadExecutor _instance; //Field offset: 0x0
	private readonly ConcurrentQueue<Action> actions; //Field offset: 0x20

	public static MainThreadExecutor Instance
	{
		 get { } //Length: 254
	}

	public MainThreadExecutor() { }

	private void Awake() { }

	public void Enqueue(Action action) { }

	public static MainThreadExecutor get_Instance() { }

	private void Update() { }

}
