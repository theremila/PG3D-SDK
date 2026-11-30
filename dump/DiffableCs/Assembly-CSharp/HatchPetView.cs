//Type is in global namespace

internal sealed class HatchPetView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 下丑丝世且丑下一丒
	{
		public bool animationDone; //Field offset: 0x10
		public bool resultReady; //Field offset: 0x11
		public HatchPetView <>4__this; //Field offset: 0x18
		public Action showResult; //Field offset: 0x20

		public 下丑丝世且丑下一丒() { }

		internal void 丒七且丌且丁上丌丑() { }

		internal void 丙丐一下上七七丆丘(世与下东丛丞专东丝 result) { }

		internal void 东与丐丒万丆东丒不() { }

	}

	[CompilerGenerated]
	private Action 丝一丈丘世丛丛且丏; //Field offset: 0x50
	[CompilerGenerated]
	private Action 业不丘丄丐丟下丟世; //Field offset: 0x58
	[CompilerGenerated]
	private Action 丏丛丂七世丙丌万丅; //Field offset: 0x60
	[CompilerGenerated]
	private Action 丗七不丁丒丑丐上一; //Field offset: 0x68
	[CompilerGenerated]
	private Action 丛丞丆丟一与丄丒丑; //Field offset: 0x70
	[CompilerGenerated]
	private Action 丐且丈丕丂丆丛丁不; //Field offset: 0x78
	private 丈东且与上丕丅丟丄 丏三下丗丅丁丂丌丙; //Field offset: 0x80
	private 世与下东丛丞专东丝 丂下东且丞丝专丂东; //Field offset: 0x88
	private 业丆一不上丏丌丞丈 丛丒丏万丙丗丅丙东; //Field offset: 0x90
	private 丂七丙丟丛东丄丑丑 丌丘丄且万丟丗丑下; //Field offset: 0x98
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
	private bool 丑丛丈丌丘丛丅丅一; //Field offset: 0x1B8
	private HatchingEggRefsHolder 丆世丅丙七丑丝丟丅; //Field offset: 0x1C0
	private GameObject 丐不丄丗丄丙下与丂; //Field offset: 0x1C8
	public AnimationCoroutineRunner petProfileAnimationRunner; //Field offset: 0x1D0

	internal event Action 丏丛丂七世丙丌万丅
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 丐且丈丕丂丆丛丁不
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 丗七不丁丒丑丐上一
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 业不丘丄丐丟下丟世
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 丛丞丆丟一与丄丒丑
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 丝一丈丘世丛丛且丏
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	public 业丆一不上丏丌丞丈 万上东七世丒万丏丟
	{
		 get { } //Length: 8
	}

	public 丈东且与上丕丅丟丄 丈东且与上丕丅丟丄
	{
		 get { } //Length: 8
	}

	public 丂七丙丟丛东丄丑丑 业丘一专丂丁东丑丗
	{
		 get { } //Length: 47
	}

	public 世与下东丛丞专东丝 丞丒丝丕丞丅下丘丛
	{
		 get { } //Length: 8
	}

	public HatchPetView() { }

	public 业丆一不上丏丌丞丈 get_CurrentPetItem() { }

	public 丂七丙丟丛东丄丑丑 get_CurrentPetParams() { }

	public 世与下东丛丞专东丝 get_HatchResult() { }

	public 丈东且与上丕丅丟丄 get_ItemEgg() { }

	public void U_CollectPet() { }

	public void U_Hatch() { }

	public void U_HatchEnd() { }

	public void U_UpgradePet() { }

	private void 七丟专七丞上万丑丟() { }

	[CompilerGenerated]
	internal void 丆丅丛与丕丌世丛丙(Action 丞丟丟上七丗不下丐) { }

	internal void 万丅七丞丅丕专下上(丙丌专三丙业丒丗丏 丕丞上丑丙且丒丟世) { }

	[CompilerGenerated]
	internal void 丈丞七万丁下业丝不(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 三一丌不上七不万一(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 三丈丟丁一丈丙丌七(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 三且万丐丘丂三七丒(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 丌万丄丘丈丂下丙丏(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 丒丏上东丟丄专下下(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 专万且下与万丈且丄(Action 丞丟丟上七丗不下丐) { }

	private void 专丞丆丁万丟丗丗丏() { }

	[CompilerGenerated]
	internal void 且丑不丁专与丞丛丒(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal void 世丁丘丌丛不丈与丛(Action 丞丟丟上七丗不下丐) { }

	internal void 丙一丈丞上万丑业丝(丈东且与上丕丅丟丄 丆丐丐丁丏丟丕专丝) { }

	private void 丞丄丗丂丛不丘不丑() { }

	[CompilerGenerated]
	internal void 丞丅丌丅丝丝丙丗下(Action 丞丟丟上七丗不下丐) { }

	private void 丞万与丂丒丛万一且() { }

	[CompilerGenerated]
	internal void 丞东上丞三东丟丕丂(Action 丞丟丟上七丗不下丐) { }

	private void 丟丏丅且丒上丑不丒(GameObject 丁丟丝世丅上丅丂丞) { }

	private void 丟业不丞丘丂丌丗丞(丂七丙丟丛东丄丑丑 且丆与丕丗一七丙丗) { }

}
