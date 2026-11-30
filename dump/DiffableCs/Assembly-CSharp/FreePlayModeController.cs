//Type is in global namespace

internal sealed class FreePlayModeController : OnlineModeController
{
	internal const int 丂丌丝业万世丄丅三; //Field offset: 0x0
	public FreeplayModeVehicleController vehicleController; //Field offset: 0x320
	public FreeplayScoreController timeScoreController; //Field offset: 0x328
	public 东丑万丄丂世三丐下 squadUiController; //Field offset: 0x330
	private FreeplayVehicleSpawnSelector 世丞与且七丛丝丈丐; //Field offset: 0x338
	[SerializeField]
	private AudioClip carSpawnSound; //Field offset: 0x340
	internal 丒七丂丌丆不丘且丂 丙万丙丟丌丛丗专万; //Field offset: 0x348
	[SerializeField]
	private AudioSourcesManager audioManager; //Field offset: 0x350

	internal FreeplayVehicleSpawnSelector 丁丞丌丈三且丙丞东
	{
		internal set { } //Length: 159
	}

	internal bool 万丒丗丝且万专业丟
	{
		internal get { } //Length: 27
	}

	internal virtual bool 丝不丝世东丒且丝丆
	{
		internal get { } //Length: 3
	}

	public FreePlayModeController() { }

	public virtual void Initialize() { }

	public virtual void LocalEndMode(BaseConditionEndRound 丏一丁丆丗丁丝与丈) { }

	private void OnDestroy() { }

	private void OnPhotonPlayerConnected(丆与丘万丌丒丒丌丁 且丄丐丄丒丌东丙万) { }

	private void OnPhotonPlayerDisconnected(丆与丘万丌丒丒丌丁 且丄丐丄丒丌东丙万) { }

	private void Start() { }

	internal virtual bool 一丑丏七丛丑业丏丑(丗丙下业丄与丄专丈 丗丁丈丒丕三丗东丅) { }

	internal virtual bool 一专七不丆丗丒丈丅() { }

	internal virtual bool 一丕世一丙且与丕上() { }

	internal void 一东一丗业丈丂丂丐(string 丙丐丅丟丕丌丘丌与, NetworkStartTable 丝丆丈丌丟丄丑下丌) { }

	internal bool 丂丆丒丐丁丁丝七七(string 七丌且丞丟与丁丕丗) { }

	[CompilerGenerated]
	private void 丂丒不丙业丟丙业丘() { }

	internal void 丂丛东丝丗不丑业丐(FreeplayVehicleSpawnSelector 丞丟丟上七丗不下丐) { }

	internal virtual void 七专丈丕丘丞丄下与(AudioSourseOnOff 与七万丘且上丅丘丌) { }

	protected virtual void 丅丂下丕丑不东丆与() { }

	internal void 丆下丐丏丈丕丄丛丑(Player_move_c 丒丐丈上丐丈丆丞丘, bool 下三丞丑丆东专丂下) { }

	internal void 万丄丐丒丁丏丅三丗() { }

	internal bool 丈丟丘业世丒业丑丆() { }

	internal bool 不丆丂三丙上丟丞三(FreeplayVehicleOwner 丝上丘七业且丞丟丛) { }

	protected virtual void 不丏丐业丄丈专丏丌(bool 万丁丝丝丄且丆不业) { }

	private void 丑三七下丂丑七七丞(丂丟丟一七丄丌且丘 东七丕下下且丟东一) { }

	protected virtual void 丑丙且丏丐丘丟三七() { }

	internal virtual void 丗世丒七丛丆丒丂丄() { }

	internal virtual bool 且三万丗东丑丄丙丆(AudioSourseOnOff 与七万丘且上丅丘丌) { }

	internal void 世万丟上世下东丁下() { }

	internal bool 丘丐七一丐丕丈下丗(Player_move_c 丝丆丈丌丟丄丑下丌) { }

	private void 丙丁丗丄丌丑一业上() { }

	internal void 丝丘丅专丕丐世与上(NetworkStartTable 丈丌丄丏丌丒丂丗丟) { }

}
