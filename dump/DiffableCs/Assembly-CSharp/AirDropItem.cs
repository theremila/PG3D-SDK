//Type is in global namespace

public class AirDropItem : PGBehaviour
{
	public double timeStart; //Field offset: 0x50
	public float heightFly; //Field offset: 0x58
	public double timeFly; //Field offset: 0x60
	public int chestIndex; //Field offset: 0x68
	public Transform shuttle; //Field offset: 0x70
	public GameObject smokePrefab; //Field offset: 0x78
	public GameObject curSmoke; //Field offset: 0x80

	public AirDropItem() { }

	private void Start() { }

	private void Update() { }

}
