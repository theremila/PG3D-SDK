//Type is in global namespace

internal sealed class BuffSystem : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Object, 世丙丅丆丄上丌上丄> <>9__60_0; //Field offset: 0x8
		public static Func<Object, 丟丕丂丂世且丁丒业> <>9__61_0; //Field offset: 0x10
		public static Func<丗丐万丌丑丄丌且且, Dictionary`2<String, Object>> <>9__62_0; //Field offset: 0x18
		public static Func<丟丕丂丂世且丁丒业, Int32> <>9__63_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal 丟丕丂丂世且丁丒业 丌丗丟丒三万下与业(object o) { }

		internal int 专丌丅丄丒丘业且下(丟丕丂丂世且丁丒业 o) { }

		internal Dictionary<String, Object> 丕丌丛下一丕丟万七(丗丐万丌丑丄丌且且 o) { }

		internal 世丙丅丆丄上丌上丄 丝专丐下丟丄丂丌且(object e) { }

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

	private class 一东三上丐三丌丗世
	{
		public int 与丝丞丅东丆专丅丏; //Field offset: 0x10
		public SituationBuffType 专万丁丌且丌万丟丘; //Field offset: 0x14
		public float 丆丄丕专丏丝丌且不; //Field offset: 0x18
		public float 丞丑七丑丛丁下丞丆; //Field offset: 0x1C
		public float 与丒丘一丌不万万丘; //Field offset: 0x20
		public float 丙丄丕三丒丟专三丟; //Field offset: 0x24

		public 一东三上丐三丌丗世(SituationBuffType 专万丁丌且丌万丟丘, float 丆丄丕专丏丝丌且不, float 丞丑七丑丛丁下丞丆, float 与丒丘一丌不万万丘, int 与丝丞丅东丆专丅丏) { }

		public 一东三上丐三丌丗世(Dictionary<String, Object> 丝不东丂丙万专丂万) { }

	}

	private enum 丌丂且丘丒丈丅丁丕 : int
	{
		None = 0,
		NewPlayer = 1,
		OldPlayer = 2,
		Regular = 3,
	}

	private class 丗丐万丌丑丄丌且且
	{
		public 一东三上丐三丌丗世 丝丛业丅丄且丏丑丏; //Field offset: 0x10
		private float 丞丒业下三东丒业与; //Field offset: 0x18
		public string 世世丈下丆丟丆业下; //Field offset: 0x20

		public bool 一丝丗丙丄丛丅丒下
		{
			 get { } //Length: 99
		}

		public bool 丁丆丁丘丐丌丆专丌
		{
			 get { } //Length: 51
		}

		public 丗丐万丌丑丄丌且且(一东三上丐三丌丗世 丝丛业丅丄且丏丑丏, string 丘丆且丈不丕丅丝丒) { }

		public 丗丐万丌丑丄丌且且(一东三上丐三丌丗世 丝丛业丅丄且丏丑丏, string 丘丆且丈不丕丅丝丒, float 丒丘丟丄丙上丗丅丑) { }

		public Dictionary<String, Object> 一东丗三且丁业且丏() { }

		public bool 丕且七三丏丂丑三三() { }

		public bool 丞丗世丕世丟万丝丝() { }

	}

	internal class 世丙丅丆丄上丌上丄
	{
		public float 丁丒丘丑丟丏三丙丞; //Field offset: 0x10
		public float 且丛东世丗丘万丑丙; //Field offset: 0x14
		public float 不丝且东丅丝丆三丄; //Field offset: 0x18
		public float 丕丛丕三下东丅丙三; //Field offset: 0x1C
		public float 丟专世丁且业丌下与; //Field offset: 0x20
		public float 丛一丑三一下丌世与; //Field offset: 0x24
		public float 丆丅专一丑世丕丞丟; //Field offset: 0x28
		public float 丅丆下且且专丐丁丕; //Field offset: 0x2C
		public float 丝丂丑丌丙丌丒丙下; //Field offset: 0x30
		public float 丆一丞下丁不丒不世; //Field offset: 0x34
		public float 下丛丞丞丆丐丌丈丞; //Field offset: 0x38

		public 世丙丅丆丄上丌上丄() { }

		public 世丙丅丆丄上丌上丄(Dictionary<String, Object> 丝不东丂丙万专丂万) { }

	}

	private sealed class 丞丂丞丂与三三世与 : IEqualityComparer<SituationBuffType>
	{

		public 丞丂丞丂与三三世与() { }

		public override bool Equals(SituationBuffType 丈丞丗丞丞丂世丆丒, SituationBuffType 丅三丟丌不丙丙丆世) { }

		public override int GetHashCode(SituationBuffType 且丄丐丄丒丌东丙万) { }

	}

	private enum 丟丕丂丂世且丁丒业 : int
	{
		None = 0,
		Kill = 1,
		Death = 2,
	}

	private static BuffSystem 丑丝丈下下下丁丗丒; //Field offset: 0x0
	internal const int 丕业专丅且丟三丅万; //Field offset: 0x0
	internal const int 一丈下与丄丐丟且丗; //Field offset: 0x0
	private Boolean[] 丆丞丞丙丁丄业丁丄; //Field offset: 0x20
	private 世丙丅丆丄上丌上丄[] 丗丛丘与与丂上丙下; //Field offset: 0x28
	private Dictionary<SituationBuffType, 一东三上丐三丌丗世> 丂丛丘下上与丘丗丙; //Field offset: 0x30
	private List<丗丐万丌丑丄丌且且> 丅丗丒七丛丏丌丁丑; //Field offset: 0x38
	private 丗丐万丌丑丄丌且且 丄三丞丁丅世丏丐丆; //Field offset: 0x40
	private 丗丐万丌丑丄丌且且 丘丆且丈不丕丅丝丒; //Field offset: 0x48
	private bool 丛丈丄不丟七丐东业; //Field offset: 0x50
	private bool 万丄丑世丆且丝七丕; //Field offset: 0x51
	private 丌丂且丘丒丈丅丁丕 专丂丘与下丕专一东; //Field offset: 0x54
	private 丟丕丂丂世且丁丒业[] 万七丟丙丂世丏丐丝; //Field offset: 0x58
	private bool 丌丞与丞丛业万上且; //Field offset: 0x60
	private bool 丆三下与丆丟丏万丈; //Field offset: 0x61
	private int 一丌世上与丏丞丛丐; //Field offset: 0x64
	private 一东三上丐三丌丗世 世万丏丙业七一丄丙; //Field offset: 0x68
	private float 下丗丑丆上丝丏丂丈; //Field offset: 0x70
	private float 丟与世丏丏不丑丛丅; //Field offset: 0x74
	private bool 丄丐丘下七丞上丞丐; //Field offset: 0x78
	public bool giveTryGun; //Field offset: 0x79
	public float timeForDiscount; //Field offset: 0x7C
	public int discountValue; //Field offset: 0x80
	private int 丞丕丐丄丁七世丁丑; //Field offset: 0x84
	private int 与丝一丂与丟丁丝丅; //Field offset: 0x88
	private int 丁七丅上丈丙丁丝丄; //Field offset: 0x8C
	private float 丄一丕世上且丏专丅; //Field offset: 0x90
	private float 不不丒丂万丆三丂丙; //Field offset: 0x94
	private float 丑丟业丕丅丄丁专东; //Field offset: 0x98
	private int 一业丑上东三丗丆东; //Field offset: 0x9C
	private bool 且且丆七丁丛丑丑丆; //Field offset: 0xA0
	private int 丏丞业丛下丈丅世七; //Field offset: 0xA4
	private float 丞丑七丑丛丁下丞丆; //Field offset: 0xA8
	private float 丆丄丕专丏丝丌且不; //Field offset: 0xAC
	private float 丄丑丑丗三丏丒万丄; //Field offset: 0xB0
	private readonly SituationBuffType[] 丆丟万丌丞且丛业丈; //Field offset: 0xB8
	private readonly SituationBuffType[] 丆丑丙丌上三丁万丟; //Field offset: 0xC0

	public bool 万丁丄世丄丁丗上丟
	{
		 get { } //Length: 8
	}

	internal static BuffSystem 下万丝丛业丁一丕丁
	{
		internal get { } //Length: 288
	}

	public float 与上丕世且丈不丑三
	{
		 get { } //Length: 189
	}

	private 世丙丅丆丄上丌上丄 丐丄丄丐东丆丐下丘
	{
		private get { } //Length: 175
	}

	public bool 且丏万专万东一丕丙
	{
		 get { } //Length: 8
	}

	public BuffSystem() { }

	private void Awake() { }

	public void BuffsActive(bool 丞丟丟上七丗不下丐) { }

	public void CheckForPlayerBuff() { }

	public void DeathInteraction() { }

	public void EndRound() { }

	public bool get_haveAllInteractons() { }

	public bool get_haveFirstInteractons() { }

	public float get_weaponBuffValue() { }

	public float GetKillrateByInteractions() { }

	public bool haveBuffForWeapon(string 世世丈下丆丟丆业下) { }

	public void KillInteraction() { }

	public void LogFirstBattlesResult(bool 丌丞万丘万业一专不) { }

	public void OnCurrencyBuyed(bool 丁一且丅东上丏丅丄, int 丏丛七专三丕丆世一) { }

	public void OnGetProgress() { }

	public void OnGunBuyed() { }

	public void OnGunTakeOff() { }

	public void OnSomethingPurchased() { }

	public void OnTierLvlUp() { }

	public void OnTryGunBuyed(string 丄万上丆与丘且一丆) { }

	public void PlayerLeaved() { }

	public void RemoveGunBuff() { }

	public void SetGetTryGun(string 丄万上丆与丘且一丆) { }

	public void TryLoadConfig() { }

	private void 三丗世丐上世丙丕世() { }

	private void 上下丙丙三丝七丈七() { }

	private void 上东三丏丛丘不万丆() { }

	private void 下丒万三不丂丛专三(丟丕丂丂世且丁丒业 丞丟丟上七丗不下丐) { }

	private void 丌丆丞与丄丗上丙三() { }

	private float 不且丞丑与丌丘丕专(float 丞丟丟上七丗不下丐) { }

	private void 丏专丝丄丘丒万业世() { }

	private void 丐东丏专丞丒丟丑上(SituationBuffType 专万丁丌且丌万丟丘, string 丞丑世丅丗世丌丁一 = "") { }

	private void 丑不七丘丝世丗丁丐() { }

	internal static BuffSystem 丑丝丗三丁丆上一上() { }

	private void 丒丈丑丌丘丞丏丟丝(SituationBuffType 专万丁丌且丌万丟丘) { }

	private void 丗丌丞与丕丛丘世丗(丟丕丂丂世且丁丒业 丞丟丟上七丗不下丐) { }

	private float 丕丄丝丐丈万丛丘万() { }

	private 世丙丅丆丄上丌上丄 丞丒丏丙丈丗下世丈() { }

	private void 丟世丒丕不专丙不丏() { }

}
