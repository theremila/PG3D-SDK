namespace Rilisoft;

public class WeaponSkinsTestComponent : MonoBehaviour
{
	private WeaponSkin 丄一东丞丞丆丟丐专; //Field offset: 0x20
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private WeaponSkin _currentSkin; //Field offset: 0x28
	[SerializeField]
	private bool _doNotCreteBaseSkin; //Field offset: 0x30
	[SerializeField]
	private GameObject _go; //Field offset: 0x38
	private GameObject 丕丐丐丗与丛丌丈丂; //Field offset: 0x40
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private List<WeaponSkin> _skins; //Field offset: 0x48

	public WeaponSkinsTestComponent() { }

	private void OnGUI() { }

}
