//Type is in global namespace

public class PunTurnManager : PunBehaviour
{
	public const byte TurnManagerEventOffset; //Field offset: 0x0
	public const byte EvMove; //Field offset: 0x0
	public const byte EvFinalMove; //Field offset: 0x0
	public float TurnDuration; //Field offset: 0x28
	public 丑丅与丕世七下一丑 TurnManagerListener; //Field offset: 0x30
	private readonly HashSet<丐下丏丘三丙上三三> 丞丘丝丒万上世丒丝; //Field offset: 0x38
	private bool 丁丘丑三三业丄业丂; //Field offset: 0x40

	public float 七丕丐丛丅世丞丅丅
	{
		 get { } //Length: 412
	}

	public private int 丏一不下丄丒丑下东
	{
		 get { } //Length: 353
		private set { } //Length: 448
	}

	public bool 丐丟丘丞下丁丟上七
	{
		 get { } //Length: 114
	}

	public bool 专丅丘丙丛丌丝三丒
	{
		 get { } //Length: 447
	}

	public bool 业丄专下丟丏丂丒不
	{
		 get { } //Length: 175
	}

	public float 业业专丝丑丞世丌一
	{
		 get { } //Length: 438
	}

	public PunTurnManager() { }

	public void BeginTurn() { }

	public float get_ElapsedTimeInTurn() { }

	public bool get_IsCompletedByAll() { }

	public bool get_IsFinishedByMe() { }

	public bool get_IsOver() { }

	public float get_RemainingSecondsInTurn() { }

	public int get_Turn() { }

	public bool GetPlayerFinishedTurn(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	public void OnEvent(byte 丆丄丟丛丏丂丆丗万, object 丙万七丅与丄一丝丞, int 丅丕不且丙业丏丄丛) { }

	public virtual void OnPhotonCustomRoomPropertiesChanged(Hashtable 专丌世世一丝丙丁丂) { }

	public void SendMove(object 丘业七丙丏丙东下三, bool 丂丛丄业丆三丒上上) { }

	private void Start() { }

	private void Update() { }

	private void 一世丞丘不不与与丟(int 丞丟丙丅下万丒丙七) { }

}
