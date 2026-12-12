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
	private List<LogicInfoBaseBot> 丘专丂不丂丘上丈上; //Field offset: 0x28
	public BotAiController botController; //Field offset: 0x30
	[CompilerGenerated]
	private Action<BaseBot> 业丐丆不丞丟丐下一; //Field offset: 0x38
	[CompilerGenerated]
	private Action 丁七丒七丙丞丅丑与; //Field offset: 0x40
	private BaseBot 专与不丌丁七下丄丐; //Field offset: 0x48
	public Animation animation; //Field offset: 0x50
	private float 丘不丕上丙专上丒丞; //Field offset: 0x58
	private bool 专东东丛三下丛丄丂; //Field offset: 0x5C

	internal event Action 丁七丒七丙丞丅丑与
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action<BaseBot> 业丐丆不丞丟丐下一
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
	internal void 七不丅与丏丞且丁万(Action<BaseBot> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丄丝丌上世一上与上(Action<BaseBot> 丞丟丙丅下万丒丙七) { }

	private void 丌丌丛专丝丂上丙不(LogicInfoBaseBot 三世丒不不丂一丄丛) { }

	[CompilerGenerated]
	internal void 丐丐丙丂东丒一不丒(Action 丞丟丙丅下万丒丙七) { }

	private LogicInfoBaseBot 丑丄丝丐丁七丂丝丁() { }

	private LogicInfoBaseBot 专丄业且一且东丏丌() { }

	[CompilerGenerated]
	internal void 专东丞丟丂下万丙丈(Action 丞丟丙丅下万丒丙七) { }

	private void 丙丙世丞专业丁丕丞(BaseBot 丗上丟丙丏且七丒万, float 万丏丌业东丈丏丅丗) { }

	private void 丟丟万世且丌丟不七(BaseBot 丗上丟丙丏且七丒万, float 丛东丁业丅一东七丐, bool 丆丄丌业丄丙丅且丈 = true, 丆七丂不万万丆与下 丁下丗丏丛丄万不下 = 0) { }

}
