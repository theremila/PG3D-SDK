namespace PGCompany.Campaign._5Chapter;

[RequireComponent(typeof(SphereCollider))]
public sealed class CampaignWeaponPickup : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丒上丕世丂丒丕丈丙 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CampaignWeaponPickup <>4__this; //Field offset: 0x20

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
		public 丒上丕世丂丒丕丈丙(int <>1__state) { }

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

	private const string 丗一万下丂业且丗丛; //Field offset: 0x0
	[SerializeField]
	private string weaponPrefabName; //Field offset: 0x20
	[SerializeField]
	private int ammoInClip; //Field offset: 0x28
	[SerializeField]
	private int ammoInBackpack; //Field offset: 0x2C
	[SerializeField]
	private float rotationSpeed; //Field offset: 0x30
	[SerializeField]
	private Vector3 rotationAxis; //Field offset: 0x34
	[SerializeField]
	private Vector3 visualRotationOffset; //Field offset: 0x40
	[SerializeField]
	private Vector3 visualLocationOffset; //Field offset: 0x4C
	[SerializeField]
	private SphereCollider sphereCollider; //Field offset: 0x58
	private Transform 丅丈业丐专丝三丆下; //Field offset: 0x60
	private bool 丌丑且下丛东丞丗丝; //Field offset: 0x68
	private WeaponSounds 丛丄丌七丙丕丑丟丏; //Field offset: 0x70

	public CampaignWeaponPickup() { }

	private void Awake() { }

	private void OnTriggerEnter(Collider 丙丁不下下丅东丄三) { }

	private void Update() { }

	private static void 丁东丌丟丑丟丁丑不(GameObject 下丑丆丘专丙丌与丆) { }

	private bool 丁丝丂上七丑东不丏(string 丈专丘丄丈丛东丛丞) { }

	private static bool 丏丙专与丞丐丐丏丂(Collider 丙丁不下下丅东丄三, Player_move_c 一丐丈世丐世丙丙一) { }

	[IteratorStateMachine(typeof(丒上丕世丂丒丕丈丙))]
	private IEnumerator 丐丘丅丑专万一丙丐() { }

	private void 专丏丅丒丌且丙丆万(GameObject 丄业丑业丂丕下丈与) { }

	[CompilerGenerated]
	private void 东丛丁上丑丒万丘下(GameObject 丌丐与丅专七丞与丄) { }

}
