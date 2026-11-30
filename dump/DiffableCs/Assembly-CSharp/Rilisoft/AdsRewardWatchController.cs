namespace Rilisoft;

internal abstract class AdsRewardWatchController : MonoBehaviour
{
	private static Dictionary<丏丕下不丗东七丝丒, 丏丕下不丗东七丝丒> 下三丛世丄与专丂丅; //Field offset: 0x0
	protected static 丏丕下不丗东七丝丒 丅且七丅丅丌丘下三; //Field offset: 0x8
	protected 七业丙三丅丙且丈东 丈丏丆丝丄丟万上丁; //Field offset: 0x20
	protected int 一丅丝丕丛丘世丙丂; //Field offset: 0x28
	protected ReusableRewardedVideo 世上丆万丕丝且万丌; //Field offset: 0x30
	[SerializeField]
	protected GameObject _rewardedVideoParent; //Field offset: 0x38
	protected string 丒丟专丞丆丏与下业; //Field offset: 0x40

	private static CultureInfo 上专东下丏万下一七
	{
		private get { } //Length: 64
	}

	public bool 丏七丆丄下丁丈丝三
	{
		 get { } //Length: 140
	}

	public GameObject 丑三丞丙丈丂丝丞与
	{
		 get { } //Length: 124
	}

	public ReusableRewardedVideo 丑不上丅丑丆一不三
	{
		 get { } //Length: 1319
	}

	protected override bool 丕丄丌丟丘丙丞上丂
	{
		 get { } //Length: 64
	}

	protected abstract string 丝与丝丏上丝丗专丞
	{
		 get { } //Length: 0
	}

	private static AdsRewardWatchController() { }

	protected AdsRewardWatchController() { }

	public override void AccrueReward(int 丐丄丗丑丗丁丆万丁) { }

	public void EnterWacthing() { }

	public void ExitWacthing() { }

	public bool get_IsRewardVideoShowing() { }

	public ReusableRewardedVideo get_RewardedVideo() { }

	public GameObject get_RewardedVideoParent() { }

	public static 丏丕下不丗东七丝丒 GetCountKey(丏丕下不丗东七丝丒 丞丝丒万丄上丒丅丑) { }

	public string GetErrorCode() { }

	public override void OnAdWatchedSuccessfully(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	protected void OnDestroy() { }

	public override void OnDiscardWatching(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	public override void OnEnterWatching(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	public void OnExitWatching(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	public void OnShow(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	public override void OnSwonRewardVideo() { }

	public override void ResetReward(int 丐丄丗丑丗丁丆万丁) { }

	public override bool TryShowAdcInterface() { }

	public void UpdateDefKey(丏丕下不丗东七丝丒 丞丝丒万丄上丒丅丑) { }

	protected override void 一丆丏丄丑丆丈丙丛() { }

	protected bool 丁与丘丄丁丗丝不专(string 七丗不下丒七七业丐, string 丁丛丒丑七三丑一万 = "") { }

	protected static void 丂丈三丐丈一丘与丅(DateTime 丅世丕丛丝不且丒丝) { }

	private static bool 七世丏丌丗丂丁丟东() { }

	internal void 丄丆一丑万丒世丞丈(GameObject 三业丆丁丞下丒丌万) { }

	internal static Nullable<DateTime> 丅丞不丞丈丒专丅世() { }

	internal static KeyValuePair<DateTime, Int32> 下丞不七丞丟丗丙丄() { }

	protected bool 丌丕世丏丟丛世丌与(bool 不丂丅丒一丁七丑丗, out string 且与丆丐业丗丒丟丝, bool 上业丙世一专七丝丐 = false) { }

	protected override bool 不丌世丘丂丅丕丙专() { }

	protected static int 与世丑下不丅世丙不(DateTime 不丗丐上丙丌丑丐万) { }

	private static CultureInfo 丏一三丈丝与一丐丂() { }

	protected bool 专下丝丘业丁丟丌东(string 七丗不下丒七七业丐, string 丁丛丒丑七三丑一万 = "") { }

	protected static bool 且丐丏丙丄丆业世丘(string 丐下下丅三丞丒丞丏, out string 七丗不下丒七七业丐) { }

	protected void 且丒丘丑丆丑一三丄(七业丙三丅丙且丈东 丙东丝上丑东丐专丙) { }

	private bool 世东七丌丕世业东上(丄不丄且丑世丕丗丈 东丆丐世丞且丁丒丗, 七业丙三丅丙且丈东 丙东丝上丑东丐专丙, DateTime 不丐丈丑业丝且三世) { }

	internal bool 丝丝丈下丌丄丈专与(bool 不丂丅丒一丁七丑丗 = false, bool 丙丁丄丞丂上丕世丏 = false) { }

	protected void 丟不丁丄丄丆丐丆丌(object 丂且一丙丅丄丆丕下, Task<String> 三丆专丒丆丙丗丕上) { }

	protected static bool 丟丒三丐三七专丅下(string 丐下下丅三丞丒丞丏, out string 七丗不下丒七七业丐) { }

	protected abstract string 丟且丆世上上万丗丒() { }

}
