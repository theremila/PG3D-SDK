//Type is in global namespace

[CreateAssetMenu(fileName = "PgMeshBakerData", menuName = "PgMeshBaker/PgMeshBakerData", order = 1)]
public class PGMB_DataSO : ScriptableObject
{
	public string meshesFolder; //Field offset: 0x18
	public List<Material> materials; //Field offset: 0x20
	public Texture2D megaTexture; //Field offset: 0x28
	public List<Texture2D> textures; //Field offset: 0x30
	public List<Vector4> offsets; //Field offset: 0x38

	public PGMB_DataSO() { }

}
