//Type is in global namespace

public class TramController : MonoBehaviour, 丌三业丗丞与丕下丅
{
	internal static TramController 上业三三专丝世业世; //Field offset: 0x0
	public TramPath startPath; //Field offset: 0x20
	[HideInInspector]
	public List<TramPath> allPath; //Field offset: 0x28
	[HideInInspector]
	public List<TramPath> checkpoints; //Field offset: 0x30
	public TramObject tramObject; //Field offset: 0x38
	internal PhotonView 世丄与丛丌丑且世业; //Field offset: 0x40
	private List<Player_move_c> 下丈丑一丒七丌世丏; //Field offset: 0x48
	public float timeToSyncTram; //Field offset: 0x50
	public float timeToMoveBack; //Field offset: 0x54
	private double 丂丐与丑上丈一丙丁; //Field offset: 0x58
	private float 丈丘丈丄业丕上丄且; //Field offset: 0x60
	private float 丌丘丁且上丐丈三丁; //Field offset: 0x64
	private int 丛丈丘丞丂丒丁丘丙; //Field offset: 0x68
	private float 丆丅丕丝丅一世丗丞; //Field offset: 0x6C

	public TramController() { }

	public int AttackPlayersOnTram() { }

	private void Awake() { }

	public 丏丏丒丘丙丞下万下 GetCheckpointsProgress() { }

	public 丏丏丒丘丙丞下万下 GetCheckpointsProgressFor(float 世丄万丂业丒丆丝专) { }

	public float GetCurrentDistanceProgress() { }

	public float GetCurrentProgress() { }

	public float GetDistanceProgressFor(float 丈丞上万丈丁东专丐) { }

	public TramPath GetPathByIndex(int 东三丑丗丟丟丑丘与) { }

	public void OnCheckpointReached(TramPath 丟丆丙丁丗上丄东丆) { }

	private void OnDestroy() { }

	public void OnEndReached(TramPath 丟丆丙丁丗上丄东丆) { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	private void OnPhotonPlayerConnected(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	public void RegisterMyPlayerInTram(bool 丞不东专三且丗世丟) { }

	public void RegisterTramObject(TramObject 专丗不丘丈下世丅丄) { }

	public void ResetForNewMatch() { }

	public void SendGateAttack() { }

	private void Update() { }

	private bool 丂丏七丐丆一业丟丂(Player_move_c 一丐丈世丐世丙丙一) { }

	private void 丑丈三上丌丝丟下丒(float 丌一下且丘丗下丙世) { }

	private void 专万丅一丐业丌丗万(int 万丒丁丒东下一丁丑) { }

	private bool 且丏丁丑上丄丝丑丏(Player_move_c 一丐丈世丐世丙丙一) { }

	private void 丙一丞丈七一丗丌且(double 丏一丒上丛丝丏三丌) { }

	private void 丛丈与丘东丆丕丗且(int 万丒丁丒东下一丁丑) { }

	private void 丟专丐丏丒丅与丏丁(float 丈丞上万丈丁东专丐) { }

}
