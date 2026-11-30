//Type is in global namespace

public class TramController : MonoBehaviour, 三上丏丆东丙下丂丐
{
	internal static TramController 下万丝丛业丁一丕丁; //Field offset: 0x0
	public TramPath startPath; //Field offset: 0x20
	[HideInInspector]
	public List<TramPath> allPath; //Field offset: 0x28
	[HideInInspector]
	public List<TramPath> checkpoints; //Field offset: 0x30
	public TramObject tramObject; //Field offset: 0x38
	internal PhotonView 丞万下且丄与上且丙; //Field offset: 0x40
	private List<Player_move_c> 下丂丕与一丅业丙丁; //Field offset: 0x48
	public float timeToSyncTram; //Field offset: 0x50
	public float timeToMoveBack; //Field offset: 0x54
	private double 与丅丞丄不丐丗不丙; //Field offset: 0x58
	private float 与专不丟丝丆业东上; //Field offset: 0x60
	private float 丏丕丕万且丕一丟丛; //Field offset: 0x64
	private int 丝下业丅丒丙丂业世; //Field offset: 0x68
	private float 丟三丝丞丕丌上丛丝; //Field offset: 0x6C

	public TramController() { }

	public int AttackPlayersOnTram() { }

	private void Awake() { }

	public 万丗丐业丝丞丕且且 GetCheckpointsProgress() { }

	public 万丗丐业丝丞丕且且 GetCheckpointsProgressFor(float 业丟丛一与七东丈丆) { }

	public float GetCurrentDistanceProgress() { }

	public float GetCurrentProgress() { }

	public float GetDistanceProgressFor(float 丈丟丌丞丕丛东丛丄) { }

	public TramPath GetPathByIndex(int 丏丛七专三丕丆世一) { }

	public void OnCheckpointReached(TramPath 丄上业丆丑七且丞不) { }

	private void OnDestroy() { }

	public void OnEndReached(TramPath 丄上业丆丑七且丞不) { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	private void OnPhotonPlayerConnected(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	public void RegisterMyPlayerInTram(bool 丒丄丙丗世丙上上丌) { }

	public void RegisterTramObject(TramObject 丄七丈丝不丏丌丞丄) { }

	public void ResetForNewMatch() { }

	public void SendGateAttack() { }

	private void Update() { }

	private void 下丐丙且业丏丄世上(float 丏丂丛丄专丕丒三世) { }

	private void 下专万丆丂丁丒且业(int 一世丕丝丒上丒上下) { }

	private void 丌丞丟丒专丑丂业丈(float 丈丟丌丞丕丛东丛丄) { }

	private void 丒丟不丘世丄三专丝(int 一世丕丝丒上丒上下) { }

	private void 且丙七丅世七万丁与(double 与丒丘一丌不万万丘) { }

	private bool 丛万专上丆下且丆三(Player_move_c 丝丆丈丌丟丄丑下丌) { }

	private bool 丝丐与丆丛丑三与且(Player_move_c 丝丆丈丌丟丄丑下丌) { }

}
