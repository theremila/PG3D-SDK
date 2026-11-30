//Type is in global namespace

[RequireComponent(typeof(UIToggle))]
[RequireComponent(typeof(UISprite))]
public class RilisoftAlphaToggle : MonoBehaviour
{
	private UIToggle 丐世三东丕丄七丂丟; //Field offset: 0x20
	private UISprite 世丏丙丂丘与丝不丈; //Field offset: 0x28
	[Range(0, 1)]
	public float alphaOffState; //Field offset: 0x30
	[Range(0, 1)]
	public float alphaOnState; //Field offset: 0x34

	public RilisoftAlphaToggle() { }

	public void OnAlphaChange() { }

	private void OnDestroy() { }

	private void Start() { }

}
