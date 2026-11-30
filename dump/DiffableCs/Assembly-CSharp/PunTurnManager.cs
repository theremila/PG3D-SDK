//Type is in global namespace

public class PunTurnManager : PunBehaviour
{
	public const byte TurnManagerEventOffset; //Field offset: 0x0
	public const byte EvMove; //Field offset: 0x0
	public const byte EvFinalMove; //Field offset: 0x0
	public float TurnDuration; //Field offset: 0x28
	public 与上丐丑业丕与与丏 TurnManagerListener; //Field offset: 0x30
	private readonly HashSet<丆与丘万丌丒丒丌丁> 万一不丛丙丑万丌丆; //Field offset: 0x38
	private bool 专丙丆不丆上丕丒丄; //Field offset: 0x40

	public bool 三七丂丛丅丆丝丞丕
	{
		 get { } //Length: 447
	}

	public float 三丄三下东三三下丞
	{
		 get { } //Length: 438
	}

	public float 丐上丐一丟丁丆丘上
	{
		 get { } //Length: 412
	}

	public bool 丘七东业丙丈丟丅三
	{
		 get { } //Length: 175
	}

	public private int 业东丄丅上上业丘丆
	{
		 get { } //Length: 353
		private set { } //Length: 448
	}

	public bool 东丆丙且丒丘七丌丝
	{
		 get { } //Length: 114
	}

	public PunTurnManager() { }

	public void BeginTurn() { }

	public float get_ElapsedTimeInTurn() { }

	public bool get_IsCompletedByAll() { }

	public bool get_IsFinishedByMe() { }

	public bool get_IsOver() { }

	public float get_RemainingSecondsInTurn() { }

	public int get_Turn() { }

	public bool GetPlayerFinishedTurn(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	public void OnEvent(byte 业丐丗与丝丅丂丟丌, object 且丒丒且丛丐丈丘不, int 世丑丙专东世七丑丘) { }

	public virtual void OnPhotonCustomRoomPropertiesChanged(Hashtable 世上丅且且一世丄上) { }

	public void SendMove(object 下丒丄且丙丘专上三, bool 丗不丕专万丗丘丐丞) { }

	private void Start() { }

	private void Update() { }

	private void 丑丗丛丈下丕丆专丟(int 丞丟丟上七丗不下丐) { }

}
