namespace PGCompany;

internal abstract class ClickDetectorBase : PGBehaviour
{
	[SerializeField]
	protected BoxCollider _collider; //Field offset: 0x50
	[SerializeField]
	private bool _isWorkInOffline; //Field offset: 0x58
	private Coroutine 丁丄下丌丕丅丕上专; //Field offset: 0x60

	protected ClickDetectorBase() { }

	private void Awake() { }

	public void HandleClicked() { }

	private void OnDisable() { }

	private void OnEnable() { }

	protected abstract bool 一丞三丕丅丈下丑一() { }

	protected abstract Vector3 丅丂万丁业业上丟丗() { }

	protected abstract void 丆丒万三专不丞丟万() { }

	protected abstract bool 丆丘与丂业丏丄丆丟() { }

	protected void 下丕丄不丆丗丛丘上() { }

	protected abstract void 世丗丞三下不丑东丑() { }

	protected abstract void 丛丝丞丗丅丟丝下且() { }

	private void 丝丌不丁三下丝丆丟() { }

}
