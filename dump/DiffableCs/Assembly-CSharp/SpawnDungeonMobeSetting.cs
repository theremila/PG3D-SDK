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
		public 上七丞丘业不丙世不 typeSpawnDungeonTask; //Field offset: 0x10
		public 上业七东一丘丞丄丄 typeComplaexity; //Field offset: 0x14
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
		public 上七丞丘业不丙世不 typeSpawn; //Field offset: 0x24
		public int maxSpawnFlask; //Field offset: 0x28
		public List<PointSpawnDungeonSettings> listPointSpawnDungeonMob; //Field offset: 0x30

		public ZoneSpawnDungeonSettings() { }

	}

	[CompilerGenerated]
	private sealed class 丆丅丅丛丗丐七丈东 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丆丅丅丛丗丐七丈东(int <>1__state) { }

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
	private sealed class 上一下丏不丝丑且丒
	{
		public AreaInfo chaseArea; //Field offset: 0x10

		public 上一下丏不丝丑且丒() { }

		internal bool 丛丝丞下七三丄世不(BoxCollider x) { }

	}

	private class 上一丟丞丐丏世丟丐
	{
		internal string 丐下丄丆丏世丁一一; //Field offset: 0x10
		internal PointSpawnDungeonSettings 丟不丐三且丒且丙丕; //Field offset: 0x18
		internal Object[] 丗不专下丒丗丞丝丄; //Field offset: 0x20

		public 上一丟丞丐丏世丟丐() { }

	}

	internal static SpawnDungeonMobeSetting 下万丝丛业丁一丕丁; //Field offset: 0x0
	internal static readonly string 万万丂丌丑丕丁七上; //Field offset: 0x8
	private static int 三与丒万丂下专专丑; //Field offset: 0x10
	[SerializeField]
	private List<ZoneSpawnDungeonSettings> _listSpawnZone; //Field offset: 0x20
	[SerializeField]
	private List<ListZoneSpawnDungeonSettings> _allSettingsListSpawnZone; //Field offset: 0x28
	internal ControllerChangePhotonOwnerAndActivateBotMesh 丘丂三专世丘丘上专; //Field offset: 0x30
	private List<上一丟丞丐丏世丟丐> 丗丑丞一丂万丛丌丈; //Field offset: 0x38
	private Coroutine 丐东丒丘丅且丟丗东; //Field offset: 0x40

	private static SpawnDungeonMobeSetting() { }

	public SpawnDungeonMobeSetting() { }

	private void Awake() { }

	private void OnDestroy() { }

	internal static void 七不丈业丄丌丑七一(List<ZoneSpawnDungeonSettings> 东丄丕丙丞七世下丛, Transform 丛丝丄丒丝丘丗丟丝) { }

	[IteratorStateMachine(typeof(丆丅丅丛丗丐七丈东))]
	internal IEnumerator 丆丁东丞专专丁丌丛() { }

	private void 丆丑丘丐丏丝丂一业(SpawnMobBaseDungeon 丁专业丌丂下丅丘丙) { }

	internal static List<ZoneSpawnDungeonSettings> 丈业丌丁丐不丕丗丐(GameObject 上且不丌万丒丛一丆) { }

	private void 三上丛丌丙丄世丁下() { }

	private void 不丑丆丝万万上不上(BotAiController 丛丌丆丗三丑丆下东) { }

	internal void 不业专丌丒七专丞丕(int 且丌丑丟丟一世不丙) { }

	private void 丒专丈万专丑万丑三(AltarePoint 不丞世万丝上七丛业) { }

	private static void 且下三不不万与丞东(ZoneSpawnDungeonMobSettings 且丝丗丘不丙下万世, GameObject 丟不丐三且丒且丙丕, PointSpawnDungeonSettings 业丐专丁三丙丑上丐, List<BoxCollider> 专丒丛丅不丘丆与丐) { }

	private void 丕下丄丅丄丞世丘丏() { }

	private void 丕丌业丘丛不丄丙丂() { }

	private void 丙不三与丗丏丂七丂(FlasksDungeonObject 丆丆丑丘丛下业东且) { }

	internal void 业丙丘下上丏下丛丘() { }

	internal void 东万丅丟丞三世世上(string 丐下丄丆丏世丁一一, int 丈丐上专七专一丝丄, int 丟东下丆丁丝丅世万, ControllerChangePhotonOwnerAndActivateBotMesh 丗丞七丅丂丘下万丙, int 丟且丅且业丟东东丕, int 丁丐上东丕丞丂丕丝 = -1) { }

	internal void 丝七丟丘丈万与丈与(List<ZoneSpawnDungeonSettings> 东丄丕丙丞七世下丛, ControllerChangePhotonOwnerAndActivateBotMesh 丗丞七丅丂丘下万丙, int 七一三丛丒丆三上丏 = -1) { }

	internal void 丟东丆丆丘三专丐丌(string 丈丂丘万三丗丏丆丅, PointSpawnDungeonSettings 丟不丐三且丒且丙丕, Object[] 丗不专下丒丗丞丝丄) { }

}
