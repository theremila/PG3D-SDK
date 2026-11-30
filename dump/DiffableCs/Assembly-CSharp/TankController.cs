//Type is in global namespace

public class TankController : MonoBehaviour, 三上丏丆东丙下丂丐
{
	internal static TankController 下万丝丛业丁一丕丁; //Field offset: 0x0
	public TankObject tankObject; //Field offset: 0x20
	internal TankDamageable 世丆七三万丟下丙且; //Field offset: 0x28
	internal PhotonView 丞万下且丄与上且丙; //Field offset: 0x30
	private List<Player_move_c> 下丂丕与一丅业丙丁; //Field offset: 0x38
	public Single[] resurrectSpeed; //Field offset: 0x40
	internal float 丒丏丕七一丝丙丌丅; //Field offset: 0x48
	public float timeToMoveBack; //Field offset: 0x4C
	private float 与专不丟丝丆业东上; //Field offset: 0x50
	private float 丄专丗丞上丟丞丐丘; //Field offset: 0x54
	internal float 与丁丑丆下丒丟且三; //Field offset: 0x58
	public TrainPathController trainPath; //Field offset: 0x60
	internal bool 丑丟丄丅丗丒不一丘; //Field offset: 0x68
	[SerializeField]
	private List<HitBox> _listAdditionalTankPoint; //Field offset: 0x70
	[CompilerGenerated]
	private Action 一东丐七丒丒丄万丄; //Field offset: 0x78

	public event Action 一东丐七丒丒丄万丄
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal bool 万业丘丈丐专丄三丟
	{
		internal get { } //Length: 64
	}

	internal bool 专丟丁丈丛东丅专丒
	{
		internal get { } //Length: 83
	}

	internal bool 且丈东丛丆丏丙丙且
	{
		internal get { } //Length: 137
	}

	internal List<HitBox> 丙丛丟丆丅丞丒万万
	{
		internal get { } //Length: 5
	}

	public TankController() { }

	[CompilerGenerated]
	public void add_onEndReached(Action 丞丟丟上七丗不下丐) { }

	public int AttackPlayersOnTram() { }

	private void Awake() { }

	public 万丗丐业丝丞丕且且 GetCheckpointsProgress() { }

	public float GetCurrentDistanceProgress() { }

	public float GetCurrentProgress() { }

	public float GetDistanceProgressFor(float 丈丟丌丞丕丛东丛丄) { }

	public void OnCheckpointReached(TramPath 丄上业丆丑七且丞不) { }

	private void OnDestroy() { }

	public void OnEndReached(TramPath 丄上业丆丑七且丞不) { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	private void OnPhotonPlayerConnected(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	public void OnTankDestroyed() { }

	public void RegisterMyPlayerInTram(bool 丒丄丙丗世丙上上丌) { }

	public void RegisterTankObject(TankObject 七丌丗世丗丞上东丅) { }

	[CompilerGenerated]
	public void remove_onEndReached(Action 丞丟丟上七丗不下丐) { }

	private void Update() { }

	internal void 丅丕七丒下丘业丞世() { }

	internal bool 丆丄丝与且丂上丄万() { }

	internal void 丆下三丈丅丏丝丏上() { }

	internal bool 万专丟丝丁丝专丂且() { }

	internal List<HitBox> 丈丞丈丕上专丟上且() { }

	private void 下专万丆丂丁丒且业(int 一世丕丝丒上丒上下) { }

	private void 丌丞丟丒专丑丂业丈(float 丈丟丌丞丕丛东丛丄) { }

	internal bool 丌丟与业万丅丁七丕() { }

	internal void 与丑丆丝万丙丅上丁(float 丒东东丙丈且不专丐) { }

	private void 与专丏东丁下丟丙丅(float 丈丟丌丞丕丛东丛丄) { }

	private void 丒丟不丘世丄三专丝(int 一世丕丝丒上丒上下) { }

	internal void 且丝专丛三丙丝下专() { }

	private void 丘丄专不丞万丘丛丂(TramPath 丄上业丆丑七且丞不) { }

	internal void 业一丗世丆丄丅丙丅() { }

	private bool 丛万专上丆下且丆三(Player_move_c 丝丆丈丌丟丄丑下丌) { }

	private bool 丝丐与丆丛丑三与且(Player_move_c 丝丆丈丌丟丄丑下丌) { }

	private void 丞且丗丈丛丄丏丌丝(float 丄丞七世不一丘专丐) { }

	internal void 丟丒丙丌丒丆丄丛丞(float 丒东东丙丈且不专丐) { }

}
