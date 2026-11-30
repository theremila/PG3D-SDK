//Type is in global namespace

[DisallowMultipleComponent]
public class SteamManager : MonoBehaviour
{
	protected static bool 不丅丆世丆且丝且丞; //Field offset: 0x0
	protected static SteamManager 丝丞丛丆东丐且丌丌; //Field offset: 0x8
	protected bool 丆不丝丐丄丏丞丌丒; //Field offset: 0x20
	protected SteamAPIWarningMessageHook_t 上丄与丄丒与下丆丕; //Field offset: 0x28

	public static bool 七丐业丕专万丞一丁
	{
		 get { } //Length: 231
	}

	protected static SteamManager 丒丘丆丒丟丕万东东
	{
		 get { } //Length: 225
	}

	public SteamManager() { }

	protected override void Awake() { }

	public static bool get_Initialized() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void InitOnPlayMode() { }

	protected override void OnDestroy() { }

	protected override void OnEnable() { }

	protected override void Update() { }

	protected static SteamManager 丑下与丕一丈丅丁丛() { }

	[MonoPInvokeCallback(typeof(SteamAPIWarningMessageHook_t))]
	protected static void 丘丁与与丌丝世丂丈(int 世丅丗万丑丑万丆丑, StringBuilder 三一丄不七丐且丝东) { }

}
