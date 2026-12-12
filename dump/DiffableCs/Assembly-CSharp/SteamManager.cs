//Type is in global namespace

[DisallowMultipleComponent]
public class SteamManager : MonoBehaviour
{
	protected static bool 专丘不丗丆下业丈业; //Field offset: 0x0
	protected static SteamManager 丞丞丂丏七丛丝世丘; //Field offset: 0x8
	protected bool 丈且一丞丄丛世丂丝; //Field offset: 0x20
	protected SteamAPIWarningMessageHook_t 丝上与世丞丗丛丝不; //Field offset: 0x28

	protected static SteamManager 丑一三丏不丞上丅万
	{
		 get { } //Length: 225
	}

	public static bool 丝丝丁丄丈一世丟下
	{
		 get { } //Length: 231
	}

	public SteamManager() { }

	protected override void Awake() { }

	public static bool get_Initialized() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void InitOnPlayMode() { }

	protected override void OnDestroy() { }

	protected override void OnEnable() { }

	protected override void Update() { }

	[MonoPInvokeCallback(typeof(SteamAPIWarningMessageHook_t))]
	protected static void 丄丟丘丅丕丌丝上不(int 上一与丆专丝丛三丆, StringBuilder 七丆丗丄丌丟丙丑丆) { }

	protected static SteamManager 丌丗丆丌不丑丝世下() { }

}
