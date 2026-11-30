namespace RilisoftBot;

internal class SwitchLogicBaseBot : MonoBehaviour
{
	internal class LogicInfoBaseBot
	{
		public float percentHealth; //Field offset: 0x10
		public BaseBot baseBot; //Field offset: 0x18
		public float mechanicalTime; //Field offset: 0x20
		public AnimationClip clip; //Field offset: 0x28

		public LogicInfoBaseBot() { }

	}

	public List<LogicInfoBaseBot> listLogicMob; //Field offset: 0x20
	private List<LogicInfoBaseBot> 与不万且丙专丅不丞; //Field offset: 0x28
	public BotAiController botController; //Field offset: 0x30
	[CompilerGenerated]
	private Action<BaseBot> 丝丌东丂丙丒丌东三; //Field offset: 0x38
	[CompilerGenerated]
	private Action 三与丛上不丑丗丙不; //Field offset: 0x40
	private BaseBot 下下七与丗丅丙丐丄; //Field offset: 0x48
	public Animation animation; //Field offset: 0x50
	private float 一下七下丝丈丂丂七; //Field offset: 0x58
	private bool 丆世东世一丆一丛丐; //Field offset: 0x5C

	internal event Action 三与丛上不丑丗丙不
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action<BaseBot> 丝丌东丂丙丒丌东三
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	public SwitchLogicBaseBot() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	[CompilerGenerated]
	internal void 万丏专丌七世丁丈丈(Action 丞丟丟上七丗不下丐) { }

	private LogicInfoBaseBot 不丂一东且丑丈上与() { }

	[CompilerGenerated]
	internal void 丑丞上丗丛七丗丅丁(Action<BaseBot> 丞丟丟上七丗不下丐) { }

	private void 丒丁丞上丟丂丛丕专(LogicInfoBaseBot 下业业丕万丈丄东且) { }

	private void 丒七下一一丁七世专(BaseBot 丛丌丆丗三丑丆下东, float 丄丞七世不一丘专丐) { }

	private void 丗丌丛丐万丄丁丞丟(BaseBot 丛丌丆丗三丑丆下东, float 丙世上丂业万丅丝丛, bool 丛丄一丛丁专不不丂 = true, 且业丏与七丘东丝丞 世丙与丙丅东丝下丈 = 0) { }

	[CompilerGenerated]
	internal void 且丐丛丛丙丗一丒专(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 丕不丏丘丑丙丏不丆(Action<BaseBot> 丞丟丟上七丗不下丐) { }

	private LogicInfoBaseBot 世业不丒丏丑丛三丄() { }

}
