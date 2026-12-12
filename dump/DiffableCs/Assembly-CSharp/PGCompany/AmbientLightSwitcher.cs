namespace PGCompany;

internal sealed class AmbientLightSwitcher : PGBehaviour
{
	[SerializeField]
	private bool _fog; //Field offset: 0x50
	[SerializeField]
	private Color _ambientLight; //Field offset: 0x54
	private 丗丅丘丕丌丏下上三 丄丘丏一丗丁与丆丛; //Field offset: 0x68

	public AmbientLightSwitcher() { }

	private void OnDisable() { }

	private void OnEnable() { }

}
