//Type is in global namespace

[CreateAssetMenu(fileName = "Terrain Data", menuName = "Terrain Data", order = 1)]
public class TerrainData : ScriptableObject
{
	public Texture2D heightMap; //Field offset: 0x18
	public Texture2D splatMap; //Field offset: 0x20
	public Texture2D minitex; //Field offset: 0x28
	public int minitexWidth; //Field offset: 0x30
	public int grid; //Field offset: 0x34
	public float MaxHeight; //Field offset: 0x38
	[Header("must be multiply of 4")]
	public int maxMeshResolution; //Field offset: 0x3C
	public float MeshOptimizationThreshold; //Field offset: 0x40
	public bool optimize; //Field offset: 0x44
	public float size; //Field offset: 0x48
	public string meshesDir; //Field offset: 0x50
	public string collidersDir; //Field offset: 0x58
	public string materialsDir; //Field offset: 0x60
	public Material commonTerrainMaterial; //Field offset: 0x68
	public Material[] materials; //Field offset: 0x70
	public Mesh[] meshes; //Field offset: 0x78
	public Mesh[] colliders; //Field offset: 0x80
	public Material previewTerrainMaterialLow; //Field offset: 0x88
	public Material previewTerrainMaterialMid; //Field offset: 0x90
	public float playerHeightUpdateThreshold; //Field offset: 0x98
	[HideInInspector]
	public Byte[] heights; //Field offset: 0xA0

	public TerrainData() { }

	private void OnEnable() { }

	private Texture2D 丏且丒丝丏丄三丛万(Texture2D 丘丙丟丌丟且丑丕一) { }

	private void 专丞丑丌丒丒丙一一() { }

}
