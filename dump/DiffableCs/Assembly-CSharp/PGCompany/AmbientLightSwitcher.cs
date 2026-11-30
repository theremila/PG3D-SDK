namespace PGCompany;

internal sealed class AmbientLightSwitcher : PGBehaviour
{
	[SerializeField]
	private bool _fog; //Field offset: 0x50
	[SerializeField]
	private Color _ambientLight; //Field offset: 0x54
	private 专上一丒专丗丟丙丘 三丈丐丅丁东丂丕丙; //Field offset: 0x68

	public AmbientLightSwitcher() { }

	private void OnDisable() { }

	private void OnEnable() { }

}
