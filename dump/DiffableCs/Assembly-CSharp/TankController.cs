//Type is in global namespace

public class TankController : MonoBehaviour, 丌三业丗丞与丕下丅
{
	internal static TankController 上业三三专丝世业世; //Field offset: 0x0
	public TankObject tankObject; //Field offset: 0x20
	internal TankDamageable 一丗丟丙且丟丟丆丁; //Field offset: 0x28
	internal PhotonView 世丄与丛丌丑且世业; //Field offset: 0x30
	private List<Player_move_c> 下丈丑一丒七丌世丏; //Field offset: 0x38
	public Single[] resurrectSpeed; //Field offset: 0x40
	internal float 东专丕丆丞丄丁三专; //Field offset: 0x48
	public float timeToMoveBack; //Field offset: 0x4C
	private float 丈丘丈丄业丕上丄且; //Field offset: 0x50
	private float 丄丌与丈东丏丂业世; //Field offset: 0x54
	internal float 与丑丑丐不三下丏世; //Field offset: 0x58
	public TrainPathController trainPath; //Field offset: 0x60
	internal bool 丛丑丟丆丈丛丒不丆; //Field offset: 0x68
	[SerializeField]
	private List<HitBox> _listAdditionalTankPoint; //Field offset: 0x70
	[CompilerGenerated]
	private Action 丏丛丑丆上三世七丏; //Field offset: 0x78

	public event Action 丏丛丑丆上三世七丏
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal List<HitBox> 一业三丞一万三丂丒
	{
		internal get { } //Length: 5
	}

	internal bool 丅三与下丘丟丒丏丛
	{
		internal get { } //Length: 64
	}

	internal bool 上一丘丂下不丗丘万
	{
		internal get { } //Length: 137
	}

	internal bool 丕且丆丙丆东上业丂
	{
		internal get { } //Length: 83
	}

	public TankController() { }

	[CompilerGenerated]
	public void add_onEndReached(Action 丞丟丙丅下万丒丙七) { }

	public int AttackPlayersOnTram() { }

	private void Awake() { }

	public 丏丏丒丘丙丞下万下 GetCheckpointsProgress() { }

	public float GetCurrentDistanceProgress() { }

	public float GetCurrentProgress() { }

	public float GetDistanceProgressFor(float 丈丞上万丈丁东专丐) { }

	public void OnCheckpointReached(TramPath 丟丆丙丁丗上丄东丆) { }

	private void OnDestroy() { }

	public void OnEndReached(TramPath 丟丆丙丁丗上丄东丆) { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	private void OnPhotonPlayerConnected(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	public void OnTankDestroyed() { }

	public void RegisterMyPlayerInTram(bool 丞不东专三且丗世丟) { }

	public void RegisterTankObject(TankObject 丐丆丄专丛丅丄丁与) { }

	[CompilerGenerated]
	public void remove_onEndReached(Action 丞丟丙丅下万丒丙七) { }

	private void Update() { }

	private bool 丂丏七丐丆一业丟丂(Player_move_c 一丐丈世丐世丙丙一) { }

	private void 丂丞丌丞一丟丕一丟(float 万丏丌业东丈丏丅丗) { }

	internal bool 七丅且不丞丏丂业七() { }

	internal void 三丙业且丙丘七丙业() { }

	private void 上下丁与丑七世不丑(float 丈丞上万丈丁东专丐) { }

	internal void 不丄东不丟丌上丌丐() { }

	internal void 不与且丘与丅世丈万(float 七丆丞专东丙丁丁东) { }

	internal void 不专一丞下丐丗丘三() { }

	internal void 与丅丕七丂一专丙万(float 七丆丞专东丙丁丁东) { }

	private void 专万丅一丐业丌丗万(int 万丒丁丒东下一丁丑) { }

	internal List<HitBox> 丗丝业七专丂上丒丈() { }

	internal void 且丅丛丑丛业一上丏() { }

	private bool 且丏丁丑上丄丝丑丏(Player_move_c 一丐丈世丐世丙丙一) { }

	private void 丕丂丏丑丘丛丐上专(TramPath 丟丆丙丁丗上丄东丆) { }

	internal bool 业丐丑七丕业丑丟丗() { }

	private void 丛丈与丘东丆丕丗且(int 万丒丁丒东下一丁丑) { }

	internal bool 东丝丑丟丁丒丝丝不() { }

	private void 丟专丐丏丒丅与丏丁(float 丈丞上万丈丁东专丐) { }

}
