namespace UnityEngine.Purchasing.Extension;

internal class UnityUtil : IUtil
{
	private static readonly List<RuntimePlatform> s_PcControlledPlatforms; //Field offset: 0x0
	private IThreadUtils m_ThreadUtils; //Field offset: 0x10
	private IMonoBehaviourUtil m_MonoBehaviourUtils; //Field offset: 0x18

	public override event Action<Boolean> focusChanged
	{
		 add { } //Length: 73
		 remove { } //Length: 73
	}

	public override string gameVersion
	{
		 get { } //Length: 64
	}

	public override string unityVersion
	{
		 get { } //Length: 64
	}

	private static UnityUtil() { }

	[Preserve]
	public UnityUtil(IThreadUtils threadUtils, IMonoBehaviourUtil monoBehaviorUtil) { }

	public override void add_focusChanged(Action<Boolean> value) { }

	public override string get_gameVersion() { }

	public override string get_unityVersion() { }

	public override void OpenURL(string url) { }

	public override void remove_focusChanged(Action<Boolean> value) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ResetStaticsOnLoad() { }

	public override void RunOnMainThread(Action runnable) { }

	private override object Uniject.IUtil.InitiateCoroutine(IEnumerator start) { }

}
