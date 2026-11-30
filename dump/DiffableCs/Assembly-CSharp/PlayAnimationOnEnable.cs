//Type is in global namespace

public class PlayAnimationOnEnable : MonoBehaviour
{
	[SerializeField]
	private Animator animator; //Field offset: 0x20
	[SerializeField]
	private string animationTriggerName; //Field offset: 0x28

	public PlayAnimationOnEnable() { }

	private void OnEnable() { }

}
