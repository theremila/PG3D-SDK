//Type is in global namespace

public class WeaponBonusItem : MonoBehaviour, 丞丑丁与上东丗丝丌
{
	[CompilerGenerated]
	private sealed class 上一下丏不丝丑且丒
	{
		public ItemRecord rec; //Field offset: 0x10

		public 上一下丏不丝丑且丒() { }

		internal bool 丝上丘丏一丂业丒丏(丁不上丒丝丏东丈丅 w) { }

	}

	[CompilerGenerated]
	private sealed class 不一业东上且丅丌丁
	{
		public ItemRecord rec; //Field offset: 0x10

		public 不一业东上且丅丌丁() { }

		internal bool 丕丕东丅三世下丌七(丁不上丒丝丏东丈丅 w) { }

	}

	[CompilerGenerated]
	private sealed class 丕专三丘万且上丆丅
	{
		public GameObject prefabModel; //Field offset: 0x10
		public WeaponBonusItem <>4__this; //Field offset: 0x18
		public WeaponSounds ws; //Field offset: 0x20

		public 丕专三丘万且上丆丅() { }

		internal void 丌丈丄丟丕丐丗丏万(GameObject manipulateObject, Vector3 positionShop, Vector3 rotationShop, string readableName, float scaleCoefShop, int tier, int league) { }

		internal void 丏上丟丗丙万丅丗上(GameObject p) { }

	}

	[CompilerGenerated]
	private sealed class 东且与万丅丐丕丕上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponBonusItem <>4__this; //Field offset: 0x20
		private 丕专三丘万且上丆丅 <>8__1; //Field offset: 0x28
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
		public 东且与万丅丐丕丕上(int <>1__state) { }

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

	internal static float 丄下不专万丛业上丒; //Field offset: 0x0
	private Transform 三上丁丗丒上七丏丗; //Field offset: 0x20
	public string weaponPrefabName; //Field offset: 0x28
	public bool isUsedBonus; //Field offset: 0x30
	private float 丅丂三业万世与且且; //Field offset: 0x34
	public int previewIndex; //Field offset: 0x38
	public int ownerId; //Field offset: 0x3C
	private float 不一七丞丝丕丅丟丈; //Field offset: 0x40
	private float 三一下丆丑丏东丆业; //Field offset: 0x44
	public int ammoInClip; //Field offset: 0x48
	public int initialAmmoInBackUp; //Field offset: 0x4C
	public bool isMineBonus; //Field offset: 0x50
	private bool 丅下丌丄丐丙丁一丄; //Field offset: 0x51
	private WeaponSounds 丑业丙丕专丂丙丐丞; //Field offset: 0x58
	private bool 丌七丙丌丅丙丌下丆; //Field offset: 0x60
	private float 上丝丈丞丞三且丗丌; //Field offset: 0x64
	private float 丅不业丅丁丒丕丌一; //Field offset: 0x68
	private float 世丌专丈丁丄丕与丁; //Field offset: 0x6C
	public float progressLockMineBonus; //Field offset: 0x70
	private GameObject 且丗丄东不丏丆丒世; //Field offset: 0x78
	private bool 丘丟丗七丑丟丆下丁; //Field offset: 0x80

	public override bool 丂丕不丒丂万丂东丅
	{
		 get { } //Length: 3
	}

	public override 业丌丂丐丐丛丕不丑 上丑上丟丏七丈丒丕
	{
		 get { } //Length: 3
	}

	private static WeaponBonusItem() { }

	public WeaponBonusItem() { }

	public override void AddToPlayer() { }

	public override bool AlreadyHaveThisWeapon() { }

	private void Awake() { }

	public override bool get_IsPlayerInsideAutoPickUpArea() { }

	public override 业丌丂丐丐丛丕不丑 get_objectType() { }

	public void GetBonus() { }

	public void GetBonusRPC(int 一世丕丝丒上丒上下) { }

	public override int GetCurrentAmmoInBackpack() { }

	public override int GetCurrentAmmoInClip() { }

	public override ItemRarity GetRarity() { }

	public override string GetWeaponName() { }

	public void InitBonus(int 丙丛丄丐丑丞丂丂三, int 东丁丝与丂东丅万与, string 东丅丈丏下丟东丙丏) { }

	public override bool IsGadget() { }

	private void OnDestroy() { }

	public void RemoveWeaponPreview(int 丙丛丄丐丑丞丂丂三, int 东丁丝与丂东丅万与) { }

	public void SetIndex(int 丙丛丄丐丑丞丂丂三, int 东丁丝与丂东丅万与) { }

	public void SetWeaponName(string 丈丕且三丘世丙丗丄, int 丙丛丄丐丑丞丂丂三, int 东丁丝与丂东丅万与) { }

	private void Update() { }

	private override Transform 一专丒丗丅丆丈一不() { }

	private void 丄丐丆丛业东丄东下() { }

	[IteratorStateMachine(typeof(东且与万丅丐丕丕上))]
	private IEnumerator 上丛丒东不东丂丑丂(int 丙丛丄丐丑丞丂丂三, int 东丁丝与丂东丅万与) { }

	private void 世下丆与且与丅下丑(bool 丌丕丕丘丙与丈丟丟 = false) { }

	private void 丙与丟丑丂丄丕丛丂() { }

}
