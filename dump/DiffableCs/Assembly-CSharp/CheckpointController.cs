//Type is in global namespace

[RequireComponent(typeof(BoxCollider))]
public class CheckpointController : MonoBehaviour
{
	internal static CheckpointController 上业三三专丝世业世; //Field offset: 0x0
	public PlayerCheckpoint startCheckpoint; //Field offset: 0x20
	private PlayerCheckpoint 丄丑一丞丄丛业丕东; //Field offset: 0x28
	public PlayerCheckpoint savedCheckpoint; //Field offset: 0x30
	private List<PlayerCheckpoint> 丅丟丅丁丞丈丑丘三; //Field offset: 0x38
	private int 业丐七丄不丞专丏上; //Field offset: 0x40
	private float 丄丅下丌丌丛丆东丏; //Field offset: 0x44
	private 不世下丈一丅不丐一 上一丞业业丆丐丛世; //Field offset: 0x48
	public float reachedDistance; //Field offset: 0x50
	private int 上丂丕丘丗世专丕业; //Field offset: 0x54
	private bool 丌专丈业丛丂七丑业; //Field offset: 0x58
	[HideInInspector]
	public bool runFinishedOnce; //Field offset: 0x59
	internal float 专丞东丗丌丁且丅丂; //Field offset: 0x5C
	[HideInInspector]
	public int bestLapTimeMili; //Field offset: 0x60
	[HideInInspector]
	public int lapRecordTimeMili; //Field offset: 0x64
	private bool 丟丁一丑万与且东三; //Field offset: 0x68
	private bool 丈业丈丏一丒丂七丗; //Field offset: 0x69
	private bool 丝丂丙丝丂万丂丂丟; //Field offset: 0x6A
	private bool 丄丅丕丗下一万不丞; //Field offset: 0x6B
	private int 一丁三丞丐丂且下丆; //Field offset: 0x6C

	public private bool 一丞业下丒丒丕一丝
	{
		 get { } //Length: 195
		private set { } //Length: 4
	}

	public bool 丁丄与专丌东丐业三
	{
		 get { } //Length: 5
	}

	public int 丁万丏丈且丅丒丂丂
	{
		 get { } //Length: 4
	}

	public int 东上不丒上一丆七丂
	{
		 get { } //Length: 220
	}

	public float 丞下丕世丏三丕丘丅
	{
		 get { } //Length: 29
		 set { } //Length: 30
	}

	public CheckpointController() { }

	private void Awake() { }

	public void EndRun() { }

	public void FinishRun() { }

	public bool get_CanSaveCheckpoint() { }

	public float get_distancePassed() { }

	public bool get_finishedLap() { }

	public int get_lapTimeMili() { }

	public int get_saveCheckpointPrice() { }

	public int GetFreeCheckpointsCount() { }

	public void RegisterInCheckpoint(PlayerCheckpoint 上丅丟丂丌东丛下丝, bool 丄丞下丁丘丈与丛丒) { }

	public void ResetCheckpoint() { }

	public void set_distancePassed(float 丞丟丙丅下万丒丙七) { }

	public void ShowLapFinishedInterface() { }

	public void StartNewLap() { }

	public void StartRun() { }

	public void TrySaveOnCheckpoint() { }

	private void Update() { }

	private void 丅万丕丛万三丌业专(PlayerCheckpoint 上丅丟丂丌东丛下丝) { }

	private void 万丟三丟丂东丗丈丐(float 丅不七丛丁丒丗丄丅) { }

	private void 下丌万万丛不丅丅丛(PlayerCheckpoint 上丅丟丂丌东丛下丝) { }

	private void 丑丕丒不丙丁万丂七(bool 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 丟丞丁东下三丕丂三() { }

}
