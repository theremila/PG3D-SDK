namespace PGCompany.Samustai.Misc;

public class PlatformUIComponentsActivator : MonoBehaviour
{
	[SerializeField]
	[Tooltip("Components to deactivate on non-mobile platforms")]
	private UIBasicSprite[] _uiComponents; //Field offset: 0x20
	private bool 不丅丈七丗上业与丆; //Field offset: 0x28

	public PlatformUIComponentsActivator() { }

	private void Awake() { }

}
