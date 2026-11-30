//Type is in global namespace

internal sealed class PlaneIsInside : BaseIsInside
{
	[SerializeField]
	private BoxCollider _boxCollider; //Field offset: 0x50
	[SerializeField]
	private List<BoxCollider> _listCollider; //Field offset: 0x58

	public PlaneIsInside() { }

	private void Awake() { }

	public virtual bool IsInside(Vector3 丟不丐三且丒且丙丕) { }

	public bool IsInsideBox(BoxCollider 丕丈丞丝丝丞丆丌且, Vector3 丟不丐三且丒且丙丕) { }

}
