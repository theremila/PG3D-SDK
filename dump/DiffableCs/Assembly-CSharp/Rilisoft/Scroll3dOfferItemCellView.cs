namespace Rilisoft;

public class Scroll3dOfferItemCellView : BaseOfferItemCellView
{
	[CompilerGenerated]
	private sealed class 丅丗丏丙业丅万丁丛
	{
		public Scroll3dOfferItemCellView <>4__this; //Field offset: 0x10
		public ItemRecord weaponRecord; //Field offset: 0x18
		public CategoryNames category; //Field offset: 0x20
		public Action<GameObject, Vector3, Vector3, Single> applyModel; //Field offset: 0x28
		public WeaponSounds ws; //Field offset: 0x30
		public Func<Boolean> isCurrent; //Field offset: 0x38

		public 丅丗丏丙业丅万丁丛() { }

		internal void 七丅七不丐业丗丛丐(GameObject manipulateObject, Vector3 positionShop, Vector3 rotationShop, float scaleCoefShop) { }

		internal void 丄丞七丐丈万专丒丛(GameObject manipulateObject, Vector3 positionShop, Vector3 rotationShop, string readableName, float scaleCoefShop, int tier, int league) { }

		internal void 下丛世下丐下丅丅丟(GameObject pref) { }

		internal void 丙丙丛七丛七下业丕(GameObject ready) { }

	}

	[CompilerGenerated]
	private sealed class 丏丙一丄下业丈东丘
	{
		public Scroll3dOfferItemCellView <>4__this; //Field offset: 0x10
		public int binding; //Field offset: 0x18
		public string itemId; //Field offset: 0x20
		public ItemRecord weaponRecord; //Field offset: 0x28

		public 丏丙一丄下业丈东丘() { }

		internal bool 丁七丟丞丘丝东丂丂() { }

		internal void 下丆下万丒丆丑三丞(GameObject loaded) { }

	}

	private const float 业丏丗下丞丘东丄丑; //Field offset: 0x0
	private const float 上丄丌业业世东丄业; //Field offset: 0x0
	[SerializeField]
	private Transform _body; //Field offset: 0x38
	[SerializeField]
	private Transform _centerObject; //Field offset: 0x40
	[SerializeField]
	private ButtonHandler _clickHandler; //Field offset: 0x48
	[SerializeField]
	private GameObject _modelHandler; //Field offset: 0x50
	private UIPanel 世与三丛丅业丄丕下; //Field offset: 0x58
	[SerializeField]
	private AnimationCurve _scaleCurve; //Field offset: 0x60
	[SerializeField]
	private UIWidget _sizeBounds; //Field offset: 0x68
	[SerializeField]
	private UIBasicSprite _texture; //Field offset: 0x70
	private int 丞丌东万与丛一丅丁; //Field offset: 0x78

	protected virtual ButtonHandler 万丞丐丕丑三丙丈丌
	{
		 get { } //Length: 5
	}

	private UIBasicSprite 世丟东丗三丐丄三丛
	{
		private get { } //Length: 107
	}

	private UIPanel 丞丑丏丒专丄丞且丕
	{
		private get { } //Length: 187
	}

	public Scroll3dOfferItemCellView() { }

	public virtual void Set(OfferItem 世丅丐丆丘业丂丒丂, Action<BaseOfferItemCellView> 丆一丗丏与上丐业一) { }

	public virtual void SetSelected(bool 丄且丝丘丑丏丝丈丅) { }

	protected virtual void Update() { }

	private void 丆专丏上丄丛丌丝且() { }

	private void 万且丆丘万丛丑丁丙() { }

	private UIBasicSprite 上丁丝三丗且三下上() { }

	private UIPanel 丒丏三上业一丏丈丕() { }

	private void 且丆丐丁丛且东丒丌() { }

	protected virtual ButtonHandler 世万上丞丒丘丅丒专() { }

	private void 世东丙丏丂丞丒丏丘(ItemRecord 一丘丒丙丑丟世丂丄, GameObject 且丅丆丆上丘万丏下, Func<Boolean> 上丂丞下七万丞丆丂) { }

}
