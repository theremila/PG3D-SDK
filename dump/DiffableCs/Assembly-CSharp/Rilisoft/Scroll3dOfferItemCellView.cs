namespace Rilisoft;

public class Scroll3dOfferItemCellView : BaseOfferItemCellView
{
	[CompilerGenerated]
	private sealed class 丌丙丌丌丄业丛丞丕
	{
		public Scroll3dOfferItemCellView <>4__this; //Field offset: 0x10
		public ItemRecord weaponRecord; //Field offset: 0x18
		public CategoryNames category; //Field offset: 0x20
		public Action<GameObject, Vector3, Vector3, Single> applyModel; //Field offset: 0x28
		public WeaponSounds ws; //Field offset: 0x30
		public Func<Boolean> isCurrent; //Field offset: 0x38

		public 丌丙丌丌丄业丛丞丕() { }

		internal void 七丌丐上业丄丛丂万(GameObject manipulateObject, Vector3 positionShop, Vector3 rotationShop, string readableName, float scaleCoefShop, int tier, int league) { }

		internal void 丆丕丁万丞丄丑三丞(GameObject pref) { }

		internal void 东丐丙东丈一丒丆不(GameObject ready) { }

		internal void 丞丐业世七丑丝与七(GameObject manipulateObject, Vector3 positionShop, Vector3 rotationShop, float scaleCoefShop) { }

	}

	[CompilerGenerated]
	private sealed class 专丌七与下丛丘丘丌
	{
		public Scroll3dOfferItemCellView <>4__this; //Field offset: 0x10
		public int binding; //Field offset: 0x18
		public string itemId; //Field offset: 0x20
		public ItemRecord weaponRecord; //Field offset: 0x28

		public 专丌七与下丛丘丘丌() { }

		internal bool 下丈且东丒丁丂丝丞() { }

		internal void 不丝丝一丘丑且丐世(GameObject loaded) { }

	}

	private const float 丈丈丌丗丘世丄丏一; //Field offset: 0x0
	private const float 下三丂下丒丟业丁东; //Field offset: 0x0
	[SerializeField]
	private Transform _body; //Field offset: 0x38
	[SerializeField]
	private Transform _centerObject; //Field offset: 0x40
	[SerializeField]
	private ButtonHandler _clickHandler; //Field offset: 0x48
	[SerializeField]
	private GameObject _modelHandler; //Field offset: 0x50
	private UIPanel 丂丈丛丌东东万丑丈; //Field offset: 0x58
	[SerializeField]
	private AnimationCurve _scaleCurve; //Field offset: 0x60
	[SerializeField]
	private UIWidget _sizeBounds; //Field offset: 0x68
	[SerializeField]
	private UIBasicSprite _texture; //Field offset: 0x70
	private int 丝一丏且上丗丆丘丛; //Field offset: 0x78

	protected virtual ButtonHandler 三一丑丗丁丞丞丛丐
	{
		 get { } //Length: 5
	}

	private UIPanel 上丑东丏专丐七丄丗
	{
		private get { } //Length: 187
	}

	private UIBasicSprite 丌丕丅丄且丙下且一
	{
		private get { } //Length: 107
	}

	public Scroll3dOfferItemCellView() { }

	public virtual void Set(OfferItem 万丙且丕丑丛丕下下, Action<BaseOfferItemCellView> 丈上丌不丑且上丞丗) { }

	public virtual void SetSelected(bool 丅丌丌丈万业丆且七) { }

	protected virtual void Update() { }

	private void 丂且丙下丞且世丛下(ItemRecord 丅东丁七丝丏不一丈, GameObject 上业下专丅三丄与丐, Func<Boolean> 丐不东万不丅丄业丏) { }

	private UIPanel 万三丌丙丟丄丅世丑() { }

	private void 上不丄丗丗丕丈且丛() { }

	private UIBasicSprite 丑丁丒专且丐丐三专() { }

	private void 丒万丗专业与丈东丑() { }

	protected virtual ButtonHandler 东丒东三丐世丙丌且() { }

	private void 丝丆不万下丆丝丐专() { }

}
