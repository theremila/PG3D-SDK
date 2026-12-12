//Type is in global namespace

public class SpawnDungeonMobeSetting : MonoBehaviour
{
	internal class AreaInfo
	{
		public Vector3 centerArea; //Field offset: 0x10
		public Vector3 sizeArea; //Field offset: 0x1C

		public AreaInfo() { }

	}

	internal class ListZoneSpawnDungeonSettings
	{
		public List<ZoneSpawnDungeonSettings> listZoneSpawn; //Field offset: 0x10

		public ListZoneSpawnDungeonSettings() { }

	}

	internal class PointSpawnDungeonSettings
	{
		public 丅下下丛丂世丗丄丈 typeSpawnDungeonTask; //Field offset: 0x10
		public 丙东三丙丁七丂专丏 typeComplaexity; //Field offset: 0x14
		public List<AreaInfo> chaseListArea; //Field offset: 0x18
		public List<AreaInfo> patrolListArea; //Field offset: 0x20
		public float radiusCaptured; //Field offset: 0x28
		public List<Single> pointForPlayer; //Field offset: 0x30
		public float timeForGivePoints; //Field offset: 0x38
		public float maxCapturePoint; //Field offset: 0x3C
		public Vector3 centerPoint; //Field offset: 0x40
		public bool checkWeight; //Field offset: 0x4C
		public string nameMob; //Field offset: 0x50

		public PointSpawnDungeonSettings() { }

	}

	internal class ZoneSpawnDungeonSettings
	{
		public string nameZone; //Field offset: 0x10
		public Vector3 centerPoint; //Field offset: 0x18
		public 丅下下丛丂世丗丄丈 typeSpawn; //Field offset: 0x24
		public int maxSpawnFlask; //Field offset: 0x28
		public List<PointSpawnDungeonSettings> listPointSpawnDungeonMob; //Field offset: 0x30

		public ZoneSpawnDungeonSettings() { }

	}

	private class 丐且丁且且丌三下下
	{
		internal string 丞七专万丞丐一三丒; //Field offset: 0x10
		internal PointSpawnDungeonSettings 上丅丟丂丌东丛下丝; //Field offset: 0x18
		internal Object[] 上丗丝万七丅丏万且; //Field offset: 0x20

		public 丐且丁且且丌三下下() { }

	}

	[CompilerGenerated]
	private sealed class 丐丞万上丏丐丈不丌
	{
		public AreaInfo chaseArea; //Field offset: 0x10

		public 丐丞万上丏丐丈不丌() { }

		internal bool 不一丕丒丛丄丟丐七(BoxCollider x) { }

	}

	[CompilerGenerated]
	private sealed class 丑丕万丞丟下业一且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SpawnDungeonMobeSetting <>4__this; //Field offset: 0x20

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
		public 丑丕万丞丟下业一且(int <>1__state) { }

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

	internal static SpawnDungeonMobeSetting 上业三三专丝世业世; //Field offset: 0x0
	internal static readonly string 一丛丂丑不丏上丅且; //Field offset: 0x8
	private static int 业专丈万丁丈丑丙丕; //Field offset: 0x10
	[SerializeField]
	private List<ZoneSpawnDungeonSettings> _listSpawnZone; //Field offset: 0x20
	[SerializeField]
	private List<ListZoneSpawnDungeonSettings> _allSettingsListSpawnZone; //Field offset: 0x28
	internal ControllerChangePhotonOwnerAndActivateBotMesh 万丂丌丙丁丆且丗七; //Field offset: 0x30
	private List<丐且丁且且丌三下下> 丐世上丈丘丄丟丕丛; //Field offset: 0x38
	private Coroutine 与丄丈丅丄一业丑丟; //Field offset: 0x40

	private static SpawnDungeonMobeSetting() { }

	public SpawnDungeonMobeSetting() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void 七下一业丟一丒丁丐(BotAiController 丗上丟丙丏且七丒万) { }

	private void 七丟业丝丄业丂七丄() { }

	internal void 丄上丞丒丑三三丐丄(int 丗丟世下不不丂丄丁) { }

	private void 丆上与世且三丑下东() { }

	private static void 丏丅丗且丁丅丑丞丐(ZoneSpawnDungeonMobSettings 丈世世丅丟下专丝丌, GameObject 上丅丟丂丌东丛下丝, PointSpawnDungeonSettings 与丄丛世不且丟下与, List<BoxCollider> 丘七七一丌丐丅丝丌) { }

	private void 丐丐丗东上丟且丈丛(AltarePoint 世一世丒且一丏三丝) { }

	internal void 丑丕七不丑丈七丅丏(string 七丆丏万世万与丒专, PointSpawnDungeonSettings 上丅丟丂丌东丛下丝, Object[] 上丗丝万七丅丏万且) { }

	private void 丒三一丙下丙丙丟下() { }

	internal void 丗丄丗且丐世丂万丂(List<ZoneSpawnDungeonSettings> 丁丕下万丆且丂一丟, ControllerChangePhotonOwnerAndActivateBotMesh 三丒东三丙丕丐丄丞, int 三丝丅丝丘丄丗丈丒 = -1) { }

	internal static List<ZoneSpawnDungeonSettings> 丗丞丟丁世万下丛丌(GameObject 丂丄丝丂业一丝丆丟) { }

	internal void 丕丌丛丐丈丅丝丕东(string 丞七专万丞丐一三丒, int 三丝丁丗丝丝丙且丗, int 一不且业丑业丙丁业, ControllerChangePhotonOwnerAndActivateBotMesh 三丒东三丙丕丐丄丞, int 不丒丐丆七下且丂丅, int 丑不三不丝三丕丝丟 = -1) { }

	internal void 丕丏丛业丙丂丙专世() { }

	internal static void 世丈丛不一一丙丌丘(List<ZoneSpawnDungeonSettings> 丁丕下万丆且丂一丟, Transform 丝丏丗丛专不丅丗丘) { }

	[IteratorStateMachine(typeof(丑丕万丞丟下业一且))]
	internal IEnumerator 世丑丘丂七七世七不() { }

	private void 业丝丌丕丑丞丗丄丗(FlasksDungeonObject 七丛丏丛丄丁与丆丏) { }

	private void 丛东丂上三丙丈上丝(SpawnMobBaseDungeon 业丁丒且丈不业东丐) { }

}
