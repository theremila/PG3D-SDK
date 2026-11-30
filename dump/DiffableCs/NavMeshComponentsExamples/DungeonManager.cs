//Type is in global namespace

[DefaultExecutionOrder(-200)]
public class DungeonManager : MonoBehaviour
{
	public int m_Width; //Field offset: 0x20
	public int m_Height; //Field offset: 0x24
	public float m_Spacing; //Field offset: 0x28
	public GameObject[] m_Tiles; //Field offset: 0x30

	public DungeonManager() { }

	private void Awake() { }

}
