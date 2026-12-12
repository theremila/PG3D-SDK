//Type is in global namespace

internal sealed class BoxIsInside : BaseIsInside
{
	[SerializeField]
	private BoxCollider _boxCollider; //Field offset: 0x50
	[SerializeField]
	private List<BoxCollider> _listCollider; //Field offset: 0x58

	public BoxIsInside() { }

	private void Awake() { }

	public virtual bool IsInside(Vector3 上丅丟丂丌东丛下丝) { }

	public bool IsInsideBox(BoxCollider 丙丅丝一一丈丝上下, Vector3 上丅丟丂丌东丛下丝) { }

	public void SetRadius(float 万丘三一丕万业丂不) { }

}
