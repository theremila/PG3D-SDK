//Type is in global namespace

public class PlatformDependent : MonoBehaviour
{
	[SerializeField]
	[Tooltip("activate to use without graphicsHolder")]
	private bool onAwake; //Field offset: 0x20
	[SerializeField]
	[Tooltip("false = active on mobile, true = active on pc")]
	private bool invert; //Field offset: 0x21

	public PlatformDependent() { }

	public override void Apply(bool 丟不丌七丏丟世丕丕) { }

	private void Awake() { }

}
