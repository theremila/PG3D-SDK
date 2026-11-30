//Type is in global namespace

[RequireComponent(typeof(BoxCollider))]
public class CheckpointController : MonoBehaviour
{
	internal static CheckpointController 下万丝丛业丁一丕丁; //Field offset: 0x0
	public PlayerCheckpoint startCheckpoint; //Field offset: 0x20
	private PlayerCheckpoint 丞丕丕丐与丄世丟与; //Field offset: 0x28
	public PlayerCheckpoint savedCheckpoint; //Field offset: 0x30
	private List<PlayerCheckpoint> 与丏丛三世丐且不丞; //Field offset: 0x38
	private int 丟丌且丂丈丞丒丟业; //Field offset: 0x40
	private float 丒东丐下丄世上丟丘; //Field offset: 0x44
	private 丈丄世东丕丞七丐丝 丂专丄丙丌丕丅丑丏; //Field offset: 0x48
	public float reachedDistance; //Field offset: 0x50
	private int 丆丛与与丄世七丈七; //Field offset: 0x54
	private bool 且丗丞丂丝丝一丁一; //Field offset: 0x58
	[HideInInspector]
	public bool runFinishedOnce; //Field offset: 0x59
	internal float 丂丂丌丆一不且七丝; //Field offset: 0x5C
	[HideInInspector]
	public int bestLapTimeMili; //Field offset: 0x60
	[HideInInspector]
	public int lapRecordTimeMili; //Field offset: 0x64
	private bool 丄丑与丕丄丂丅丆世; //Field offset: 0x68
	private bool 丞一三丕东东丝丂万; //Field offset: 0x69
	private bool 专丗丈丙专丙且丒丒; //Field offset: 0x6A
	private bool 丗上丘世丅不丏丟丒; //Field offset: 0x6B
	private int 丛上七东一丙与丟丑; //Field offset: 0x6C

	public private bool 万丅七丄业业丕丆万
	{
		 get { } //Length: 195
		private set { } //Length: 4
	}

	public float 丐丂专丞丅丘东丑丑
	{
		 get { } //Length: 29
		 set { } //Length: 30
	}

	public bool 丑丕丐万丄东丑专丙
	{
		 get { } //Length: 5
	}

	public int 世丐丗丝丈丟丈丑不
	{
		 get { } //Length: 4
	}

	public int 丝不丐丑专下丗丕世
	{
		 get { } //Length: 220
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

	public void RegisterInCheckpoint(PlayerCheckpoint 丟不丐三且丒且丙丕, bool 下世丂七与丐业丒七) { }

	public void ResetCheckpoint() { }

	public void set_distancePassed(float 丞丟丟上七丗不下丐) { }

	public void ShowLapFinishedInterface() { }

	public void StartNewLap() { }

	public void StartRun() { }

	public void TrySaveOnCheckpoint() { }

	private void Update() { }

	[CompilerGenerated]
	private void 丁丁丘不丘丅专丂丘() { }

	private void 三且丘且丂丟三丞三(bool 丞丟丟上七丗不下丐) { }

	private void 上丆丙万丘丒丂丙丞(PlayerCheckpoint 丟不丐三且丒且丙丕) { }

	private void 丒七一东丌上业丗丅(PlayerCheckpoint 丟不丐三且丒且丙丕) { }

	private void 丝丟不丄丁不世丂专(float 丑丏丗丙丄丏丁不且) { }

}
