//Type is in global namespace

public class ConsumableTouchButton : TouchButton
{
	private static ConsumableTouchButton 与丆丝东丝丌丂东丂; //Field offset: 0x0
	public UITexture duration; //Field offset: 0x88
	public UITexture cooldown; //Field offset: 0x90
	public GameObject cooldownEnds; //Field offset: 0x98
	[SerializeField]
	private UIBasicSprite consumableIcon; //Field offset: 0xA0
	[SerializeField]
	private 与七丞下丐丑丆丂且 type; //Field offset: 0xA8
	[SerializeField]
	private UILabel amountLabel; //Field offset: 0xB0
	[SerializeField]
	private GameObject iconEmpty; //Field offset: 0xB8
	[SerializeField]
	private GameObject iconConsumable; //Field offset: 0xC0
	[SerializeField]
	private GameObject stateUsing; //Field offset: 0xC8
	[SerializeField]
	private GameObject stateBlocked; //Field offset: 0xD0
	[SerializeField]
	private GameObject stateInterrupted; //Field offset: 0xD8
	[SerializeField]
	private UITexture usingProgress; //Field offset: 0xE0
	private bool 不不丌丕丞万丈一上; //Field offset: 0xE8
	private bool 万丐东丁与丝且丙丁; //Field offset: 0xE9
	private bool 丏丝丆丁丆世专且丌; //Field offset: 0xEA
	private GadgetCategory 丗一专丁不丘下丞东; //Field offset: 0xEC
	public GameObject cantUseConsumableObj; //Field offset: 0xF0
	private int 丐丁丛丛世丌丆丗专; //Field offset: 0xF8
	[HideInInspector]
	public bool canShowSniperHint; //Field offset: 0xFC
	private bool 丁世丅不不丅专丆东; //Field offset: 0xFD

	private bool 丆丒三专丕丗与丛下
	{
		private get { } //Length: 90
		private set { } //Length: 147
	}

	public UIBasicSprite 东丒丂万丈丝丁不丟
	{
		 get { } //Length: 119
	}

	public ConsumableTouchButton() { }

	public virtual void ButtonUpdate() { }

	public virtual bool CanPress() { }

	public void DeactivateConsumableButton() { }

	public UIBasicSprite get_ConsumableIcon() { }

	public virtual bool IsActive() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public virtual bool OnPress(bool 丘东丌丌丌万丕丗丝, Vector3 上丁丄东专丅丂丏下) { }

	public virtual void OnPressed(bool 且不丘丞七丞丐七丛) { }

	public bool Press(bool 丘东丌丌丌万丕丗丝) { }

	public virtual void Reset() { }

	internal void 丁专且东三丌且且丄(Texture 丛专三业上丟丐丆丕, 下七丈丑业万一丛丟 丄丞专且世丞丗丘万, GadgetCategory 丗一专丁不丘下丞东) { }

	private bool 东与丕与丆丐丐世丌() { }

	private void 丝丑上丝业下七丗且(与万世下丒丙业丝丌 七丏与七丆丐丞丞下, 与丐东丏上与丟与丞 丑丑东且上不丅丛丙) { }

	private void 丝专丄丂丑丐丂与丝(bool 丞丟丙丅下万丒丙七) { }

}
