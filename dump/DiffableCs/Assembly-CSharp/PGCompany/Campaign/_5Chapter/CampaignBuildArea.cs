namespace PGCompany.Campaign._5Chapter;

public class CampaignBuildArea : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丅丞丛丝业丝丅丁丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CampaignBuildArea <>4__this; //Field offset: 0x20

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
		public 丅丞丛丝业丝丅丁丂(int <>1__state) { }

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

	public 上下丘业且丙丛丟丂 buildType; //Field offset: 0x50
	[SerializeField]
	private int id; //Field offset: 0x54
	[SerializeField]
	private Transform buildPoint; //Field offset: 0x58
	[SerializeField]
	private Transform dropPoint; //Field offset: 0x60
	[SerializeField]
	private GameObject dropEffect; //Field offset: 0x68
	[SerializeField]
	private GameObject levelUpEffect; //Field offset: 0x70
	[SerializeField]
	private float disableDropPointDelay; //Field offset: 0x78
	[SerializeField]
	private CampaignBuildAreaLabel labelPrefab; //Field offset: 0x80
	[SerializeField]
	private string nameKey; //Field offset: 0x88
	[SerializeField]
	private string destroyKey; //Field offset: 0x90
	public int NeedResourceCount; //Field offset: 0x98
	public int CurrentResourceCount; //Field offset: 0x9C
	public int CurrentHealth; //Field offset: 0xA0
	public bool IsReachedMaxLevel; //Field offset: 0xA4
	public bool IsOneLevel; //Field offset: 0xA5
	private int 丕丗丏且一一丂丗三; //Field offset: 0xA8
	private float 丂丄丌丄丌丁业丟丒; //Field offset: 0xAC
	private CampaignBuildController 且一丙专丂丏丞不与; //Field offset: 0xB0
	private CampaignBuildSettings 且三丗丘专丆丁东七; //Field offset: 0xB8
	[SerializeField]
	protected GameObject currentBuilding; //Field offset: 0xC0
	[SerializeField]
	protected GameObject destroyEffect; //Field offset: 0xC8
	private CampaignBuildAreaLabel 丒丛上丌下丏业业丞; //Field offset: 0xD0
	private Action<Int32, Transform> 万与且丁专不丆丛丙; //Field offset: 0xD8
	private Action<String> 丗东上丕丂丙丞丅丙; //Field offset: 0xE0
	private TurretControllerScene 专丏三专业丄与东东; //Field offset: 0xE8
	private DamageableObject 一丄丑三丅三丙丑不; //Field offset: 0xF0
	private Action<String> 丛丄丄专丑与丌东丕; //Field offset: 0xF8

	public Transform 一丞丐业丕不七丁下
	{
		 get { } //Length: 5
	}

	public CampaignBuildArea() { }

	public void DisableDropPoint() { }

	public Transform get_DropPoint() { }

	private void OnDisable() { }

	public void SetTurretTarget(Transform 七七丁丂丘不业丏丏) { }

	public override void Setup(CampaignBuildController 上丝丑下丞不丛且丄, CampaignBuildSettings 丆不丝专丁丞丑丗丟, Action<Int32, Transform> 与七丐丗丞万七丝与 = null, Action<String> 三丛与七丄万丙丅丈 = null) { }

	public void SetupUIUpdate(Action<String> 且丟丆专上丒且与东, Action<String> 下丑丟专一上不丘上 = null) { }

	public void Shot() { }

	public override void TryLevelUp() { }

	[CompilerGenerated]
	private bool 丁东上丗丈一丝丏丄(CampaignBuildingData 丛丟丆丅丆丞丟丗丁) { }

	[IteratorStateMachine(typeof(丅丞丛丝业丝丅丁丂))]
	private IEnumerator 丅万三丒东丑不丙三() { }

	private void 上丙丁丗一丁丄丘三(float 丛东丁业丅一东七丐) { }

	private void 丏丝丗且丘丞上七丅(DamageableObject 丈丟丝丙上丒丙丅丏) { }

}
