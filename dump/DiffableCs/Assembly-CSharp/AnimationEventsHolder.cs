//Type is in global namespace

[RequireComponent(typeof(Animation))]
public class AnimationEventsHolder : MonoBehaviour
{
	internal class AnimEventsContainer
	{
		public string AnimName; //Field offset: 0x10
		public UnityEvent OnAnimStart; //Field offset: 0x18
		public UnityEvent OnAnimExit; //Field offset: 0x20

		public AnimEventsContainer(string 丞七专万丞丐一三丒) { }

	}

	[SerializeField]
	private AnimEventsContainer[] events; //Field offset: 0x20
	[SerializeField]
	private Animation animation; //Field offset: 0x28
	private string 与丗丅万世下丝丟上; //Field offset: 0x30
	private string 丌丆业丐专七丛东丄; //Field offset: 0x38
	private Dictionary<String, AnimEventsContainer> 丂七丑世丁万上下丐; //Field offset: 0x40

	public AnimationEventsHolder() { }

	private void Start() { }

	private void Update() { }

	private bool 业丅丁丙专丟丙丂与(out AnimEventsContainer 丛丁丐丈不下丑丈丈) { }

}
