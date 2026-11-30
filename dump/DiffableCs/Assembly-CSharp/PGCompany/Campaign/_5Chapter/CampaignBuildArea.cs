namespace PGCompany.Campaign._5Chapter;

public class CampaignBuildArea : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丅世丟丁业丂丝不丒 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丅世丟丁业丂丝不丒(int <>1__state) { }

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

	public 丗丂丝丛丕七丐不上 buildType; //Field offset: 0x50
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
	private int 丘丅丄丘业丐上不不; //Field offset: 0xA8
	private float 丆丄不丗业丞与世丅; //Field offset: 0xAC
	private CampaignBuildController 丛上丐下丑丈七丟丞; //Field offset: 0xB0
	private CampaignBuildSettings 丑丂丘丒丒七专世与; //Field offset: 0xB8
	[SerializeField]
	protected GameObject currentBuilding; //Field offset: 0xC0
	[SerializeField]
	protected GameObject destroyEffect; //Field offset: 0xC8
	private CampaignBuildAreaLabel 丁丈上下下三丕丅丝; //Field offset: 0xD0
	private Action<Int32, Transform> 不丌丝世丘一丒专丐; //Field offset: 0xD8
	private Action<String> 东七七丂丏不丑东丈; //Field offset: 0xE0
	private TurretControllerScene 一丄丛丘丅丂东丁丂; //Field offset: 0xE8
	private DamageableObject 丗且丌东东丏丌丛世; //Field offset: 0xF0
	private Action<String> 丒下丗丝与三丁丁丆; //Field offset: 0xF8

	public Transform 专丟东万丗丙三丛丝
	{
		 get { } //Length: 5
	}

	public CampaignBuildArea() { }

	public void DisableDropPoint() { }

	public Transform get_DropPoint() { }

	private void OnDisable() { }

	public void SetTurretTarget(Transform 下丆七丁丟万下万专) { }

	public override void Setup(CampaignBuildController 下专七丑业丐下丄不, CampaignBuildSettings 丝丙丟丅丗丛丏上丝, Action<Int32, Transform> 丛一丏专且与丌丂丟 = null, Action<String> 丙专专丝七丞七东下 = null) { }

	public void SetupUIUpdate(Action<String> 一丘丏丟丝上七丆上, Action<String> 丒东七丐丏丕上丅丆 = null) { }

	public void Shot() { }

	public override void TryLevelUp() { }

	[IteratorStateMachine(typeof(丅世丟丁业丂丝不丒))]
	private IEnumerator 七一一一专丂三专七() { }

	private void 与丕丞且丙上丗丏丄(float 丙世上丂业万丅丝丛) { }

	[CompilerGenerated]
	private bool 丏丐下东丂丂丘世丘(CampaignBuildingData 丈丞丗丞丞丂世丆丒) { }

	private void 业下丟丞万一丟丗且(DamageableObject 一丙丈丅丑一世丛丑) { }

}
