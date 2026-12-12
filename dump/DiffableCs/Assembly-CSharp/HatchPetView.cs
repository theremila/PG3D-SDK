//Type is in global namespace

internal sealed class HatchPetView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 万一专丆且丘不万丒
	{
		public bool animationDone; //Field offset: 0x10
		public bool resultReady; //Field offset: 0x11
		public HatchPetView <>4__this; //Field offset: 0x18
		public Action showResult; //Field offset: 0x20

		public 万一专丆且丘不万丒() { }

		internal void 万丐丒丁丘三上丄万() { }

		internal void 丙上丕丕丑丕世专不() { }

		internal void 丛东七丒丅丐不丅丞(业丝丘丗东丞丐万丅 result) { }

	}

	[CompilerGenerated]
	private Action 业丐丒不丛丝丅丈丐; //Field offset: 0x50
	[CompilerGenerated]
	private Action 万丞三不上丒丌丆丄; //Field offset: 0x58
	[CompilerGenerated]
	private Action 丂丙万丟丒丐丅丅丙; //Field offset: 0x60
	[CompilerGenerated]
	private Action 丛丐丑万丝专丙且一; //Field offset: 0x68
	[CompilerGenerated]
	private Action 丈上丙东七七世一东; //Field offset: 0x70
	[CompilerGenerated]
	private Action 丒丛与丟丂万丗丟三; //Field offset: 0x78
	private 世丘下丅不丗丂丗丌 丁东丂东丘丄世一丞; //Field offset: 0x80
	private 业丝丘丗东丞丐万丅 丟丘丘业丆不七丝丄; //Field offset: 0x88
	private 丂丕丌丞丏一专丂上 一丝不万专且丛三丐; //Field offset: 0x90
	private 上丕丂业丈丐七丆上 且丙丐丑丅下丁丑世; //Field offset: 0x98
	[SerializeField]
	private GameObject trainingHintAccept; //Field offset: 0xD8
	[Header("Common")]
	[SerializeField]
	private HatchEggUI hatchEggUI; //Field offset: 0xE0
	[SerializeField]
	private EggHatchResultView eggHatchResultView; //Field offset: 0xE8
	[SerializeField]
	private GameObject eggViewHolder; //Field offset: 0xF0
	[SerializeField]
	private GameObject petViewHolder; //Field offset: 0xF8
	[Header("Egg View Settins")]
	[SerializeField]
	private GameObject hatchButton; //Field offset: 0x100
	[SerializeField]
	private InventoryItemView eggItemView; //Field offset: 0x108
	[SerializeField]
	private HatchingEggRefsHolder eggExample; //Field offset: 0x110
	[SerializeField]
	private float hatchEggAnimDuration; //Field offset: 0x118
	[Header("Pet View Settins")]
	[SerializeField]
	private GameObject upgradeButton; //Field offset: 0x120
	[SerializeField]
	private Transform petObjectHolder; //Field offset: 0x128
	[SerializeField]
	private UIInput petNameInput; //Field offset: 0x130
	[SerializeField]
	private InventoryItemView petItemView; //Field offset: 0x138
	[SerializeField]
	private InventoryItemView upagradePrice; //Field offset: 0x140
	[SerializeField]
	private InventoryItemView compensationItemView; //Field offset: 0x148
	[SerializeField]
	private GameObject titleHolder; //Field offset: 0x150
	[SerializeField]
	private UILabel titleLabel; //Field offset: 0x158
	[SerializeField]
	private UILabel rareLabel; //Field offset: 0x160
	[SerializeField]
	private ProgressBarView upgradeBar_OldView; //Field offset: 0x168
	[SerializeField]
	private ProgressBarView upgradeBar_NewValue; //Field offset: 0x170
	[SerializeField]
	private UILabel curLvlLabel; //Field offset: 0x178
	[SerializeField]
	private UILabel nexLvlLabel; //Field offset: 0x180
	[SerializeField]
	private UILabel newPointCountLabel; //Field offset: 0x188
	[SerializeField]
	private GameObject upgradeParticles; //Field offset: 0x190
	[SerializeField]
	private List<GameObject> enableOnMaxLevel; //Field offset: 0x198
	[SerializeField]
	private List<GameObject> disableOnMaxLevel; //Field offset: 0x1A0
	[SerializeField]
	private List<GameObject> enableIfCanUpgrade; //Field offset: 0x1A8
	[SerializeField]
	private List<GameObject> disableIfCanUpgrade; //Field offset: 0x1B0
	private bool 丈丙丗三一丏丄一丕; //Field offset: 0x1B8
	private HatchingEggRefsHolder 丂丝丙丛丒下东丈丞; //Field offset: 0x1C0
	private GameObject 丗丙东下丆丞不东丈; //Field offset: 0x1C8
	public AnimationCoroutineRunner petProfileAnimationRunner; //Field offset: 0x1D0

	internal event Action 丂丙万丟丒丐丅丅丙
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 万丞三不上丒丌丆丄
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 丈上丙东七七世一东
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 丒丛与丟丂万丗丟三
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 业丐丒不丛丝丅丈丐
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 丛丐丑万丝专丙且一
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	public 业丝丘丗东丞丐万丅 丄丑业与丁七丁丈业
	{
		 get { } //Length: 8
	}

	public 丂丕丌丞丏一专丂上 丅丑东一丅世丕丟丛
	{
		 get { } //Length: 8
	}

	public 上丕丂业丈丐七丆上 上丐丕丄丟且丏不丂
	{
		 get { } //Length: 47
	}

	public 世丘下丅不丗丂丗丌 世丘下丅不丗丂丗丌
	{
		 get { } //Length: 8
	}

	public HatchPetView() { }

	public 丂丕丌丞丏一专丂上 get_CurrentPetItem() { }

	public 上丕丂业丈丐七丆上 get_CurrentPetParams() { }

	public 业丝丘丗东丞丐万丅 get_HatchResult() { }

	public 世丘下丅不丗丂丗丌 get_ItemEgg() { }

	public void U_CollectPet() { }

	public void U_Hatch() { }

	public void U_HatchEnd() { }

	public void U_UpgradePet() { }

	[CompilerGenerated]
	internal void 丂丒七丅世三且丗丛(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 七丅丆丄东一丒丄东(Action 丞丟丙丅下万丒丙七) { }

	private void 丆上不丌与丒丑一丂(上丕丂业丈丐七丆上 丒丌丒丘万且丑七一) { }

	[CompilerGenerated]
	internal void 丆丞丛三业上丘专丈(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 万与丐不丙世丈下万(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 上丝且丂丗业上与丌(Action 丞丟丙丅下万丒丙七) { }

	private void 丌业与东与下业丒丑(GameObject 世专丕丁丟上专东丅) { }

	[CompilerGenerated]
	internal void 不与丏丏丂丐丒丘下(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 不丕三丈丏丂丕三丞(Action 丞丟丙丅下万丒丙七) { }

	private void 不丘丘业丝丄丒丄丁() { }

	private void 与与上专丞丝丈丒丁() { }

	private void 丏丈丛丐丒丐专丌世() { }

	[CompilerGenerated]
	internal void 丑一不东丄丝东专七(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丑丕一世且东丅丅丐(Action 丞丟丙丅下万丒丙七) { }

	internal void 世丅专与且万丌丗七(世丘下丅不丗丂丗丌 上下丘且丗丝丝上丗) { }

	[CompilerGenerated]
	internal void 世世且丗上万专与丝(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 世东上万一不万丝丕(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丙丕丞七丅三丐世丄(Action 丞丟丙丅下万丒丙七) { }

	internal void 丝七丑丛丛万丛丞三(丌一一丄三丕丘丄丌 丘丆丞丈丌丛丆万丁) { }

	private void 丝丆丙丒丘丅丏业丅() { }

}
