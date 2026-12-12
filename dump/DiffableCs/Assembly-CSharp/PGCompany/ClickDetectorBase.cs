namespace PGCompany;

internal abstract class ClickDetectorBase : PGBehaviour
{
	[SerializeField]
	protected BoxCollider _collider; //Field offset: 0x50
	[SerializeField]
	private bool _isWorkInOffline; //Field offset: 0x58
	private Coroutine 世丆七东丅丕丌丛丁; //Field offset: 0x60

	protected ClickDetectorBase() { }

	private void Awake() { }

	public void HandleClicked() { }

	private void OnDisable() { }

	private void OnEnable() { }

	protected abstract void 丈不丁丘丕丐丈世下() { }

	protected abstract void 上丗丐丏丘三东东七() { }

	protected abstract Vector3 丒世丁丁专丌业丄世() { }

	protected abstract void 丗丟丙世专丙上丗丟() { }

	private void 且丟丛丝丕丘丗丒丄() { }

	protected abstract bool 丙专且丕丛且世上业() { }

	protected abstract bool 东丂丗丟丞下丄丝丅() { }

	protected void 东丅丟专丙三丒与丟() { }

}
