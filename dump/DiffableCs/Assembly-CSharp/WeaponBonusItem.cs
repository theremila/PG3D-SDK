//Type is in global namespace

public class WeaponBonusItem : MonoBehaviour, 专丂不丅丂丄与丄丙
{
	[CompilerGenerated]
	private sealed class 丅丏丅与丝丂丞且丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponBonusItem <>4__this; //Field offset: 0x20
		private 丏丆世丑不丏丕丑不 <>8__1; //Field offset: 0x28
		public int _ownerID; //Field offset: 0x30
		public int _index; //Field offset: 0x34

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丅丏丅与丝丂丞且丐(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丏丆世丑不丏丕丑不
	{
		public GameObject prefabModel; //Field offset: 0x10
		public WeaponBonusItem <>4__this; //Field offset: 0x18
		public WeaponSounds ws; //Field offset: 0x20

		public 丏丆世丑不丏丕丑不() { }

		internal void 丈丗世丅丞七下且丁(GameObject p) { }

		internal void 下丐不专一万丛世丆(GameObject manipulateObject, Vector3 positionShop, Vector3 rotationShop, string readableName, float scaleCoefShop, int tier, int league) { }

	}

	[CompilerGenerated]
	private sealed class 丐丞万上丏丐丈不丌
	{
		public ItemRecord rec; //Field offset: 0x10

		public 丐丞万上丏丐丈不丌() { }

		internal bool 丏丈世世东丁丌丈丌(三东不丁丟丛专一丝 w) { }

	}

	[CompilerGenerated]
	private sealed class 丟丙七业上不丕三万
	{
		public ItemRecord rec; //Field offset: 0x10

		public 丟丙七业上不丕三万() { }

		internal bool 不丝丁丏东专丟丌丗(三东不丁丟丛专一丝 w) { }

	}

	internal static float 丁丁丘丈丆丛三一专; //Field offset: 0x0
	private Transform 丐世上丕万丝上丐世; //Field offset: 0x20
	public string weaponPrefabName; //Field offset: 0x28
	public bool isUsedBonus; //Field offset: 0x30
	private float 丛一专丛丆东丟丒丘; //Field offset: 0x34
	public int previewIndex; //Field offset: 0x38
	public int ownerId; //Field offset: 0x3C
	private float 三丐丝丕七丏业世丌; //Field offset: 0x40
	private float 丌一丅东丗丈丂丛世; //Field offset: 0x44
	public int ammoInClip; //Field offset: 0x48
	public int initialAmmoInBackUp; //Field offset: 0x4C
	public bool isMineBonus; //Field offset: 0x50
	private bool 上上丛业与不丁丅丛; //Field offset: 0x51
	private WeaponSounds 丂业丘丙专专上丛丞; //Field offset: 0x58
	private bool 下丟与与丟下丄丌丄; //Field offset: 0x60
	private float 专丟七丘上丁专东丙; //Field offset: 0x64
	private float 丆丝且丞且丗丘万丑; //Field offset: 0x68
	private float 一下丘丞丗且丅丈下; //Field offset: 0x6C
	public float progressLockMineBonus; //Field offset: 0x70
	private GameObject 丅丛丛专丘丗丘不万; //Field offset: 0x78
	private bool 丑丁东七丂丌丕丌东; //Field offset: 0x80

	public override 丘丟下专丞丁上一与 丆丐上丛丂丏丈东丅
	{
		 get { } //Length: 3
	}

	public override bool 万丆丐丗丆丐丄万下
	{
		 get { } //Length: 3
	}

	private static WeaponBonusItem() { }

	public WeaponBonusItem() { }

	public override void AddToPlayer() { }

	public override bool AlreadyHaveThisWeapon() { }

	private void Awake() { }

	public override bool get_IsPlayerInsideAutoPickUpArea() { }

	public override 丘丟下专丞丁上一与 get_objectType() { }

	public void GetBonus() { }

	public void GetBonusRPC(int 万丒丁丒东下一丁丑) { }

	public override int GetCurrentAmmoInBackpack() { }

	public override int GetCurrentAmmoInClip() { }

	public override ItemRarity GetRarity() { }

	public override string GetWeaponName() { }

	public void InitBonus(int 丛丒上与且且丌世不, int 上丏丄丙丏丏丈与丝, string 且丅且万且丏丟下上) { }

	public override bool IsGadget() { }

	private void OnDestroy() { }

	public void RemoveWeaponPreview(int 丛丒上与且且丌世不, int 上丏丄丙丏丏丈与丝) { }

	public void SetIndex(int 丛丒上与且且丌世不, int 上丏丄丙丏丏丈与丝) { }

	public void SetWeaponName(string 七丆下丁三业丈丌丌, int 丛丒上与且且丌世不, int 上丏丄丙丏丏丈与丝) { }

	private void Update() { }

	private void 丌下丏且丐下且三不() { }

	private override Transform 与与七一丙丞下万丁() { }

	[IteratorStateMachine(typeof(丅丏丅与丝丂丞且丐))]
	private IEnumerator 业丗丞丏丒丙专不丛(int 丛丒上与且且丌世不, int 上丏丄丙丏丏丈与丝) { }

	private void 丞丑丑丆七丂丟丆一() { }

	private void 丟三丘丄丒丁丒丁丞(bool 不下丟业七丕丛世业 = false) { }

}
