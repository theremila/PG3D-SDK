//Type is in global namespace

internal sealed class BuffSystem : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Object, 丆且专丏丆丕三东丌> <>9__60_0; //Field offset: 0x8
		public static Func<Object, 业丒一丗世不丁上丛> <>9__61_0; //Field offset: 0x10
		public static Func<丞且且万三上丘业丁, Dictionary`2<String, Object>> <>9__62_0; //Field offset: 0x18
		public static Func<业丒一丗世不丁上丛, Int32> <>9__63_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal int 丁丁世万丟三丒专与(业丒一丗世不丁上丛 o) { }

		internal Dictionary<String, Object> 上丛丐丁一丟业丛专(丞且且万三上丘业丁 o) { }

		internal 丆且专丏丆丕三东丌 丘丝下七丝丐丁丏丗(object e) { }

		internal 业丒一丗世不丁上丛 东丂丂丒专专丘专丙(object o) { }

	}

	private enum SituationBuffType : int
	{
		DebuffBeforeGun = 0,
		DebuffAfterGun = 1,
		TierLvlUp = 2,
		TryGunBuff = 3,
		BuyedTryGun = 4,
		Coin1 = 5,
		Coin7 = 6,
		Coin2 = 7,
		Coin3 = 8,
		Coin4 = 9,
		Coin5 = 10,
		Coin8 = 11,
		Gem1 = 12,
		Gem2 = 13,
		Gem3 = 14,
		Gem4 = 15,
		Gem5 = 16,
		Gem6 = 17,
		Gem7 = 18,
		Count = 19,
	}

	internal class 丆且专丏丆丕三东丌
	{
		public float 丟丆丝丆丑丒丌且丈; //Field offset: 0x10
		public float 与与丒丌业丌丆专业; //Field offset: 0x14
		public float 丄丐且丅丑专丂与丄; //Field offset: 0x18
		public float 丟专一世丆七丂七丟; //Field offset: 0x1C
		public float 丟丘专世丆丕七丐且; //Field offset: 0x20
		public float 专丈且七世丐不三丕; //Field offset: 0x24
		public float 丂业上丁七丆丐七且; //Field offset: 0x28
		public float 且万丘丒丟业与上丏; //Field offset: 0x2C
		public float 一东东丆万丞与丙一; //Field offset: 0x30
		public float 丘丈专东丕世三丛丅; //Field offset: 0x34
		public float 丂丒不下丂丞丗丂一; //Field offset: 0x38

		public 丆且专丏丆丕三东丌() { }

		public 丆且专丏丆丕三东丌(Dictionary<String, Object> 丆丈七丁丒东丝丝丅) { }

	}

	private class 上丈丝丝一丒丝丝丒
	{
		public int 万下丗不专丒东丛丛; //Field offset: 0x10
		public SituationBuffType 丐丄丈业丆七丆不丕; //Field offset: 0x14
		public float 与下丘专丙万业丄丆; //Field offset: 0x18
		public float 东丘丑丗丆丕丝世上; //Field offset: 0x1C
		public float 丏一丒上丛丝丏三丌; //Field offset: 0x20
		public float 专一丄七丙丑业丈业; //Field offset: 0x24

		public 上丈丝丝一丒丝丝丒(SituationBuffType 丐丄丈业丆七丆不丕, float 与下丘专丙万业丄丆, float 东丘丑丗丆丕丝世上, float 丏一丒上丛丝丏三丌, int 万下丗不专丒东丛丛) { }

		public 上丈丝丝一丒丝丝丒(Dictionary<String, Object> 丆丈七丁丒东丝丝丅) { }

	}

	private enum 业丒一丗世不丁上丛 : int
	{
		None = 0,
		Kill = 1,
		Death = 2,
	}

	private class 丞且且万三上丘业丁
	{
		public 上丈丝丝一丒丝丝丒 七丒不世万三与丙丌; //Field offset: 0x10
		private float 丝东丟丕丛丘丌丑丅; //Field offset: 0x18
		public string 丙一下丒丗万一三丐; //Field offset: 0x20

		public bool 丄三丂业丌丆丛丄三
		{
			 get { } //Length: 99
		}

		public bool 东丏万丐且丈丗丒丈
		{
			 get { } //Length: 51
		}

		public 丞且且万三上丘业丁(上丈丝丝一丒丝丝丒 七丒不世万三与丙丌, string 下丘与下与上丈下丕) { }

		public 丞且且万三上丘业丁(上丈丝丝一丒丝丝丒 七丒不世万三与丙丌, string 下丘与下与上丈下丕, float 丆与专丕七丂丂丙三) { }

		public Dictionary<String, Object> 丆丌丝丌丝丒丗专丘() { }

		public bool 与业丞丒且丏丙丘丁() { }

		public bool 丘七丕丝一丕业东不() { }

	}

	private sealed class 丟丏七上丑上丂丌一 : IEqualityComparer<SituationBuffType>
	{

		public 丟丏七上丑上丂丌一() { }

		public override bool Equals(SituationBuffType 丛丟丆丅丆丞丟丗丁, SituationBuffType 世下业丈东丟万丝丂) { }

		public override int GetHashCode(SituationBuffType 丕世上丌丆丌丑丆且) { }

	}

	private enum 丟丘丄丛且与丆一丅 : int
	{
		None = 0,
		NewPlayer = 1,
		OldPlayer = 2,
		Regular = 3,
	}

	private static BuffSystem 丛丗丝丌丒专丘丏丂; //Field offset: 0x0
	internal const int 丏丈丟三丂丁丅东与; //Field offset: 0x0
	internal const int 东丒丙与丁不丌三丑; //Field offset: 0x0
	private Boolean[] 不丝丑丒丙丆丌与且; //Field offset: 0x20
	private 丆且专丏丆丕三东丌[] 丑世丁三不丌丘丟丏; //Field offset: 0x28
	private Dictionary<SituationBuffType, 上丈丝丝一丒丝丝丒> 下三丆丟丄丂丛丘丑; //Field offset: 0x30
	private List<丞且且万三上丘业丁> 三三丕丞丞丅一与丌; //Field offset: 0x38
	private 丞且且万三上丘业丁 三不且一丕丘丈丐下; //Field offset: 0x40
	private 丞且且万三上丘业丁 下丘与下与上丈下丕; //Field offset: 0x48
	private bool 丟丂上不万业丒不丌; //Field offset: 0x50
	private bool 丈丆专专与丘丟不下; //Field offset: 0x51
	private 丟丘丄丛且与丆一丅 上丈丂丒丒丆丑丝东; //Field offset: 0x54
	private 业丒一丗世不丁上丛[] 专下业一丙七丟丘丏; //Field offset: 0x58
	private bool 世丗丆丈业且丕丏万; //Field offset: 0x60
	private bool 丟丘丁世丁丒丏丌丐; //Field offset: 0x61
	private int 不丘丛七丐丛丌丌丘; //Field offset: 0x64
	private 上丈丝丝一丒丝丝丒 丘三丟丘一丘万业丈; //Field offset: 0x68
	private float 万万下丒丟业丙丅丟; //Field offset: 0x70
	private float 且丛丘一丅丐东丒丞; //Field offset: 0x74
	private bool 三丁丞与丌丏丌丒丕; //Field offset: 0x78
	public bool giveTryGun; //Field offset: 0x79
	public float timeForDiscount; //Field offset: 0x7C
	public int discountValue; //Field offset: 0x80
	private int 丙上丁丏丈下丅上丘; //Field offset: 0x84
	private int 丅丘世丟世上丒丒与; //Field offset: 0x88
	private int 丑下丏业世专三丟丐; //Field offset: 0x8C
	private float 与业丞丕丏丞业丆且; //Field offset: 0x90
	private float 与丐丟万丂丕专丘丏; //Field offset: 0x94
	private float 丙丞不三丙丙业不业; //Field offset: 0x98
	private int 东丄与丛下下且丂丛; //Field offset: 0x9C
	private bool 丄丏不丏且万丞丆三; //Field offset: 0xA0
	private int 丛三专丝丘七丁丝上; //Field offset: 0xA4
	private float 东丘丑丗丆丕丝世上; //Field offset: 0xA8
	private float 与下丘专丙万业丄丆; //Field offset: 0xAC
	private float 下丕丁与丁丅丞专丅; //Field offset: 0xB0
	private readonly SituationBuffType[] 东上丂丗东丈丙丑丙; //Field offset: 0xB8
	private readonly SituationBuffType[] 丏丙与丐丞丁丁丗丌; //Field offset: 0xC0

	internal static BuffSystem 上业三三专丝世业世
	{
		internal get { } //Length: 288
	}

	private 丆且专丏丆丕三东丌 不丒与三丒东下丗丌
	{
		private get { } //Length: 175
	}

	public bool 丘下丁丗与业丞三业
	{
		 get { } //Length: 8
	}

	public bool 业丂一三丙丁三丞丒
	{
		 get { } //Length: 8
	}

	public float 业下丁丆丆丏与世一
	{
		 get { } //Length: 189
	}

	public BuffSystem() { }

	private void Awake() { }

	public void BuffsActive(bool 丞丟丙丅下万丒丙七) { }

	public void CheckForPlayerBuff() { }

	public void DeathInteraction() { }

	public void EndRound() { }

	public bool get_haveAllInteractons() { }

	public bool get_haveFirstInteractons() { }

	public float get_weaponBuffValue() { }

	public float GetKillrateByInteractions() { }

	public bool haveBuffForWeapon(string 丙一下丒丗万一三丐) { }

	public void KillInteraction() { }

	public void LogFirstBattlesResult(bool 下七三七与七业丕丘) { }

	public void OnCurrencyBuyed(bool 丝不丑三丑丟七且世, int 东三丑丗丟丟丑丘与) { }

	public void OnGetProgress() { }

	public void OnGunBuyed() { }

	public void OnGunTakeOff() { }

	public void OnSomethingPurchased() { }

	public void OnTierLvlUp() { }

	public void OnTryGunBuyed(string 一丐丅世丑丑丙丞且) { }

	public void PlayerLeaved() { }

	public void RemoveGunBuff() { }

	public void SetGetTryGun(string 一丐丅世丑丑丙丞且) { }

	public void TryLoadConfig() { }

	private void 一丐丌不丌与业世上() { }

	private float 丁丑丑万丝丏丄丁专() { }

	private void 丂七三丕丙丆丂东丞(SituationBuffType 丐丄丈业丆七丆不丕, string 丈下业下丐丄丂丈丅 = "") { }

	private void 七且丄丗且丙七丆丌() { }

	private void 丄专丛丗专丐下且万() { }

	private void 丄世丛丞丐丙丒丗丕(SituationBuffType 丐丄丈业丆七丆不丕) { }

	private 丆且专丏丆丕三东丌 丄东丄且一专东专丑() { }

	private float 丅丕且丄丘上丛丆丑(float 丞丟丙丅下万丒丙七) { }

	internal static BuffSystem 丌七丟丏万丟丁丟业() { }

	private void 不与丙丏丙丄丁万专(业丒一丗世不丁上丛 丞丟丙丅下万丒丙七) { }

	private void 专世万丞丙丝且丐下() { }

	private void 东业不丛丁丁丏丒下() { }

	private void 丝丄丗专丆丙丘丂丐(业丒一丗世不丁上丛 丞丟丙丅下万丒丙七) { }

	private void 丝上东丏丌七丈三专() { }

	private void 丟一丘上世三丌上万() { }

}
