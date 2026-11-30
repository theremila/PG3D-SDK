namespace Xsolla.Core;

internal class CoroutinesExecutor : MonoBehaviour
{
	private static CoroutinesExecutor _instance; //Field offset: 0x0

	private static CoroutinesExecutor Instance
	{
		private get { } //Length: 254
	}

	public CoroutinesExecutor() { }

	private void Awake() { }

	private static CoroutinesExecutor get_Instance() { }

	public static Coroutine Run(IEnumerator coroutine) { }

	public static void Stop(Coroutine coroutine) { }

}
