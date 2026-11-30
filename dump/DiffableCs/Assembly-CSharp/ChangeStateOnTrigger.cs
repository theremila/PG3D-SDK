//Type is in global namespace

public class ChangeStateOnTrigger : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<GameObject> <>9__8_0; //Field offset: 0x8
		public static Action<Behaviour> <>9__8_1; //Field offset: 0x10
		public static Action<Behaviour> <>9__8_2; //Field offset: 0x18
		public static Action<GameObject> <>9__9_0; //Field offset: 0x20
		public static Action<GameObject> <>9__9_1; //Field offset: 0x28
		public static Action<Behaviour> <>9__9_2; //Field offset: 0x30
		public static Action<Behaviour> <>9__9_3; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		internal void 丁世丅七业丑丗丆丘(GameObject x) { }

		internal void 丄丑丕世丐丌丆丁万(GameObject x) { }

		internal void 上丑丏丝万丆不丁丘(Behaviour x) { }

		internal void 下丘且丑丛丏丏上业(GameObject x) { }

		internal void 不丐丟丏丛丝丙丏丙(Behaviour x) { }

		internal void 丒下东丝丑丒丙上丐(Behaviour x) { }

		internal void 丛丒丄东一丈万专丕(Behaviour x) { }

	}

	[SerializeField]
	private List<GameObject> _objectsToActivateOnEnter; //Field offset: 0x20
	[SerializeField]
	private List<GameObject> _objectsToDeactivateOnEnter; //Field offset: 0x28
	[SerializeField]
	private List<Behaviour> _componentsToActivateOnEnter; //Field offset: 0x30
	[SerializeField]
	private List<Behaviour> _componentsToDeactivateOnEnter; //Field offset: 0x38
	[SerializeField]
	[Space(10)]
	private List<GameObject> _objectsToActivateOnExit; //Field offset: 0x40
	[SerializeField]
	private List<GameObject> _objectsToDeactivateOnExit; //Field offset: 0x48
	[SerializeField]
	private List<Behaviour> _componentsToActivateOnExit; //Field offset: 0x50
	[SerializeField]
	private List<Behaviour> _componentsToDeactivateOnExit; //Field offset: 0x58

	public ChangeStateOnTrigger() { }

	private void OnTriggerEnter(Collider 一东上上丐与丘丐东) { }

	private void OnTriggerExit(Collider 一东上上丐与丘丐东) { }

}
