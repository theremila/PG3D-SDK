//Type is in global namespace

internal sealed class FreePlayModeController : OnlineModeController
{
	internal const int 丙且七丛丄丕且丕丑; //Field offset: 0x0
	public FreeplayModeVehicleController vehicleController; //Field offset: 0x320
	public FreeplayScoreController timeScoreController; //Field offset: 0x328
	public 丂上丟一丆不三丑丒 squadUiController; //Field offset: 0x330
	private FreeplayVehicleSpawnSelector 万丞丌丐丌丌业业丐; //Field offset: 0x338
	[SerializeField]
	private AudioClip carSpawnSound; //Field offset: 0x340
	internal 丅丂业万世世东丂丁 世上丞丛丟丞丞丂业; //Field offset: 0x348
	[SerializeField]
	private AudioSourcesManager audioManager; //Field offset: 0x350

	internal FreeplayVehicleSpawnSelector 丁丌丁丛且丏丆三丆
	{
		internal set { } //Length: 159
	}

	internal virtual bool 丁世丁丁丐丁丂丙丑
	{
		internal get { } //Length: 3
	}

	internal bool 东丆丛业丌丛丏丏丂
	{
		internal get { } //Length: 27
	}

	public FreePlayModeController() { }

	public virtual void Initialize() { }

	public virtual void LocalEndMode(BaseConditionEndRound 丛丅专丌丐丕丄东丕) { }

	private void OnDestroy() { }

	private void OnPhotonPlayerConnected(丐下丏丘三丙上三三 丕世上丌丆丌丑丆且) { }

	private void OnPhotonPlayerDisconnected(丐下丏丘三丙上三三 丕世上丌丆丌丑丆且) { }

	private void Start() { }

	private void 丁七七世七专丈丒丆() { }

	internal void 七丅丛丈丄丝且一丌() { }

	protected virtual void 七专七三一不丆三丞(bool 七丗不丑丈丘丞丅丄) { }

	internal virtual bool 丄丅丛丂丘上万东丟() { }

	[CompilerGenerated]
	private void 丅丄丆丏丂丏下丗丟() { }

	internal void 丅丌三丙世三且丑且() { }

	internal virtual bool 丅丗七七丏东万且丕(AudioSourseOnOff 丕万世丒专丄业不丝) { }

	internal bool 下丈丏丒丟丞丝三丙() { }

	internal void 丌三丑丘丈丞不丞丑(FreeplayVehicleSpawnSelector 丞丟丙丅下万丒丙七) { }

	internal bool 不丐丝丂丞丏万且丁(Player_move_c 一丐丈世丐世丙丙一) { }

	internal void 与下丑丟东丅丞丘丘(Player_move_c 七丏丈东不与丐丆上, bool 且三丗丏东丑且东且) { }

	protected virtual void 丏丐丂丌丒丝丆丙丝() { }

	internal void 丐丘丁丆业丒丘丂丏(NetworkStartTable 丈丑丝与丝丅丕上专) { }

	internal void 丑业七上丑七丗丕下(string 丛业丗丌丄丌丅丛下, NetworkStartTable 一丐丈世丐世丙丙一) { }

	internal bool 丗丌丙丟丅丒丟一丐(FreeplayVehicleOwner 丕丙丏三不丈丈下丄) { }

	protected virtual void 丕丝丒七丝丗东业专() { }

	private void 丕丟丙丒丂东丘下丈(丄丌丈丄丘与业丕丄 三一丄三丏丌与且丞) { }

	internal virtual bool 世丌三业丟七丕丄下() { }

	internal virtual void 丛丌专丗丌丁丞专世(AudioSourseOnOff 丕万世丒专丄业不丝) { }

	internal bool 丝三丘丏与丅世丆丘(string 丑丌且一不丁丈丏专) { }

	internal virtual bool 丝上下丁丞丐与东丑(丂七丗下与丌丌万丌 丒丕三丗七且丑丄且) { }

	internal virtual void 丟上丝丛丗业丁下丌() { }

}
