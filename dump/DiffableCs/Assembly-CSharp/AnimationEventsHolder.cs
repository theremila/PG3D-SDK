//Type is in global namespace

[RequireComponent(typeof(Animation))]
public class AnimationEventsHolder : MonoBehaviour
{
	internal class AnimEventsContainer
	{
		public string AnimName; //Field offset: 0x10
		public UnityEvent OnAnimStart; //Field offset: 0x18
		public UnityEvent OnAnimExit; //Field offset: 0x20

		public AnimEventsContainer(string 丐下丄丆丏世丁一一) { }

	}

	[SerializeField]
	private AnimEventsContainer[] events; //Field offset: 0x20
	[SerializeField]
	private Animation animation; //Field offset: 0x28
	private string 七丞丏丅丙且丛丞丆; //Field offset: 0x30
	private string 东丏丂下与一丏丗丛; //Field offset: 0x38
	private Dictionary<String, AnimEventsContainer> 万丕丒丛业丏世丞丄; //Field offset: 0x40

	public AnimationEventsHolder() { }

	private void Start() { }

	private void Update() { }

	private bool 丟丁业丐七丈丛丒丐(out AnimEventsContainer 丐丈丗丗丟丟三丅丌) { }

}
