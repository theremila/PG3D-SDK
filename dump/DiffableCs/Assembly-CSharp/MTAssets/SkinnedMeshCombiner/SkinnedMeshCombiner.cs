namespace MTAssets.SkinnedMeshCombiner;

public class SkinnedMeshCombiner : MonoBehaviour
{
	internal class AllInOneParams
	{
		public Material materialToUse; //Field offset: 0x10
		public 与东万丙丈下上不丒 atlasResolution; //Field offset: 0x18
		public 三且一丛丞东丌不专 mipMapEdgesSize; //Field offset: 0x1C
		public 与丞一丗世东丌丘丐 atlasPadding; //Field offset: 0x20
		public bool mergeTiledTextures; //Field offset: 0x24
		public bool mergeOnlyEqualsRootBones; //Field offset: 0x25
		public bool useDefaultMainTextureProperty; //Field offset: 0x26
		public string mainTexturePropertyToFind; //Field offset: 0x28
		public string mainTexturePropertyToInsert; //Field offset: 0x30
		public bool metallicMapSupport; //Field offset: 0x38
		public string metallicMapPropertyToFind; //Field offset: 0x40
		public string metallicMapPropertyToInsert; //Field offset: 0x48
		public bool specularMapSupport; //Field offset: 0x50
		public string specularMapPropertyToFind; //Field offset: 0x58
		public string specularMapPropertyToInsert; //Field offset: 0x60
		public bool normalMapSupport; //Field offset: 0x68
		public string normalMapPropertyToFind; //Field offset: 0x70
		public string normalMapPropertyToInsert; //Field offset: 0x78
		public bool normalMap2Support; //Field offset: 0x80
		public string normalMap2PropertyFind; //Field offset: 0x88
		public string normalMap2PropertyToInsert; //Field offset: 0x90
		public bool heightMapSupport; //Field offset: 0x98
		public string heightMapPropertyToFind; //Field offset: 0xA0
		public string heightMapPropertyToInsert; //Field offset: 0xA8
		public bool occlusionMapSupport; //Field offset: 0xB0
		public string occlusionMapPropertyToFind; //Field offset: 0xB8
		public string occlusionMapPropertyToInsert; //Field offset: 0xC0
		public bool detailAlbedoMapSupport; //Field offset: 0xC8
		public string detailMapPropertyToFind; //Field offset: 0xD0
		public string detailMapPropertyToInsert; //Field offset: 0xD8
		public bool detailMaskSupport; //Field offset: 0xE0
		public string detailMaskPropertyToFind; //Field offset: 0xE8
		public string detailMaskPropertyToInsert; //Field offset: 0xF0
		public bool pinkNormalMapsFix; //Field offset: 0xF8

		public AllInOneParams() { }

	}

	internal class JustMaterialColorsParams
	{
		public Material materialToUse; //Field offset: 0x10
		public bool mergeOnlyEqualsRootBones; //Field offset: 0x18
		public bool useDefaultColorProperty; //Field offset: 0x19
		public string colorPropertyToFind; //Field offset: 0x20
		public string mainTexturePropertyToInsert; //Field offset: 0x28

		public JustMaterialColorsParams() { }

	}

	internal class LogOfMerge
	{
		public string content; //Field offset: 0x10
		public 丝丈专业丈丅丙万业 logType; //Field offset: 0x18

		public LogOfMerge(string 丙万七丅与丄一丝丞, 丝丈专业丈丅丙万业 万丈不丏丈一丝丝且) { }

	}

	internal class OneMeshPerMaterialParams
	{
		public bool mergeOnlyEqualRootBones; //Field offset: 0x10

		public OneMeshPerMaterialParams() { }

	}

	internal class OnlyAnima2dMeshes
	{
		public 与东万丙丈下上不丒 atlasResolution; //Field offset: 0x10

		public OnlyAnima2dMeshes() { }

	}

	private class 七且丟东丟且丕丐上
	{
		public Transform 丂专丗丏丁丑丁东下; //Field offset: 0x10
		public SkinnedMeshRenderer 丟丈丄一三丂世丝丕; //Field offset: 0x18
		public int 且下丗丛丑下丛丌丐; //Field offset: 0x20

		public 七且丟东丟且丕丐上(Transform 丂专丗丏丁丑丁东下, SkinnedMeshRenderer 丟丈丄一三丂世丝丕, int 且下丗丛丑下丛丌丐) { }

	}

	private class 丄业丙丑丙丒丅丏丑
	{
		public Texture2D 丄丒丝一丏丈丞丗丒; //Field offset: 0x10
		public int 丈丐丌世丘丞上七万; //Field offset: 0x18
		public Vector2[] 丅丞丂且三丂三与丌; //Field offset: 0x20

		public 丄业丙丑丙丒丅丏丑() { }

	}

	private class 丅与丄丒丈下丗不与
	{
		public Texture2D 丒丕丘专丂丛丟七一; //Field offset: 0x10
		public Rect[] 东下丆上丛与与丒丗; //Field offset: 0x18
		public Texture2D[] 丕七丈丁东三且丈世; //Field offset: 0x20

		public 丅与丄丒丈下丗不与() { }

		public int 丙一东丟不专丙丛与(Texture2D 丈丐丑业丘东丆不丒) { }

	}

	internal enum 丆丒丅丄且丁与不专 : int
	{
		OneMeshPerMaterial = 0,
		AllInOne = 1,
		JustMaterialColors = 2,
		OnlyAnima2dMeshes = 3,
	}

	internal enum 三且一丛丞东丌不专 : int
	{
		Pixels0x0 = 0,
		Pixels16x16 = 1,
		Pixels32x32 = 2,
		Pixels64x64 = 3,
		Pixels128x128 = 4,
		Pixels256x256 = 5,
		Pixels512x512 = 6,
		Pixels1024x1024 = 7,
	}

	internal enum 三丛丞丂且丂且丄世 : int
	{
		UseQualitySettings = 0,
		Bad = 1,
		Good = 2,
		VeryGood = 3,
	}

	private class 丌丟三丐与丗丂丁业
	{
		public Texture2D 丆东专丁丅丈丛丐专; //Field offset: 0x10
		public Texture2D 三丛东丄丕丈七丂丞; //Field offset: 0x18
		public Texture2D 丈丛丆丁丆不丝丝业; //Field offset: 0x20
		public Texture2D 丄丝专下丛丂七丄丌; //Field offset: 0x28
		public Texture2D 不丑业上东不万丟丂; //Field offset: 0x30
		public Texture2D 万丐丆丈丑且业丏丅; //Field offset: 0x38
		public Texture2D 丛丑丏丂丆丗丄丁丄; //Field offset: 0x40
		public Texture2D 不丙丞丆丌丒丂丒七; //Field offset: 0x48
		public Texture2D 丙且丑业丝丗丘丝丌; //Field offset: 0x50

		public 丌丟三丐与丗丂丁业() { }

	}

	internal enum 与东万丙丈下上不丒 : int
	{
		Pixels32x32 = 0,
		Pixels64x64 = 1,
		Pixels128x128 = 2,
		Pixels256x256 = 3,
		Pixels512x512 = 4,
		Pixels1024x1024 = 5,
		Pixels2048x2048 = 6,
		Pixels4096x4096 = 7,
		Pixels8192x8192 = 8,
	}

	internal enum 与丞一丗世东丌丘丐 : int
	{
		Pixels0x0 = 0,
		Pixels2x2 = 1,
		Pixels4x4 = 2,
		Pixels8x8 = 3,
		Pixels16x16 = 4,
	}

	private class 丑丂丁专丂且丛与丁
	{
		public Matrix4x4 专三丁三下丘与丘丙; //Field offset: 0x10
		public Mesh 上业丄世三丆丞七丒; //Field offset: 0x50
		public Transform[] 丐丒东三丝一丗丆丘; //Field offset: 0x58
		public Matrix4x4[] 丂万丂万丏丆丅丈且; //Field offset: 0x60
		public Material 东世丛东丘丁丑且下; //Field offset: 0x68

		public 丑丂丁专丂且丛与丁(Matrix4x4 专三丁三下丘与丘丙, Mesh 上业丄世三丆丞七丒, Transform[] 丐丒东三丝一丗丆丘, Matrix4x4[] 丂万丂万丏丆丅丈且, Material 东世丛东丘丁丑且下) { }

	}

	private class 专丌丗七业丑一丏七
	{
		public Material 丑业三丛丞丝丑丈三; //Field offset: 0x10
		public Vector2Int 万丁丒丄丑且与与丑; //Field offset: 0x18
		public 丌丟三丐与丗丂丁业 丗丕丙丆万丏丐丞丁; //Field offset: 0x20
		public int 丈丐丌世丘丞上七万; //Field offset: 0x28
		public Vector2[] 丅丞丂且三丂三与丌; //Field offset: 0x30

		public 专丌丗七业丑一丏七() { }

	}

	private class 东丙与专丕丛丆一七
	{
		public string 不万丐下不丄丟下万; //Field offset: 0x10
		public Color 丘东专丑七丗丌业世; //Field offset: 0x18

		public 东丙与专丕丛丆一七(string 不万丐下不丄丟下万, Color 丘东专丑七丗丌业世) { }

	}

	private enum 东丙丒上与丝丁丏丗 : int
	{
		MainTexture = 0,
		MetallicMap = 1,
		SpecularMap = 2,
		NormalMap = 3,
		HeightMap = 4,
		OcclusionMap = 5,
		DetailMap = 6,
		DetailMask = 7,
	}

	internal enum 丝丈专业丈丅丙万业 : int
	{
		Assert = 0,
		Error = 1,
		Exception = 2,
		Log = 3,
		Warning = 4,
	}

	private class 丝丑丒丅与世一丘专
	{
		public Texture2D 丗丈丞丟丆丏东丟丞; //Field offset: 0x10
		public Texture2D 丐不世专下上丝上丙; //Field offset: 0x18
		public Texture2D 丁丏万丐且丒与专上; //Field offset: 0x20
		public Texture2D 世丈一丙丑丙丑万丕; //Field offset: 0x28
		public Texture2D 丟一丏丞丆丕一七与; //Field offset: 0x30
		public Texture2D 上丄丙下万下丌丑与; //Field offset: 0x38
		public Texture2D 一丐丗与丆丒丐东万; //Field offset: 0x40
		public Texture2D 一万丏丛丙上丛丙丐; //Field offset: 0x48
		public Texture2D 丒丏丏业七丄丁丈丌; //Field offset: 0x50
		public Rect[] 东下丆上丛与与丒丗; //Field offset: 0x58
		public Texture2D[] 三与丑丑丞丛丅丒丁; //Field offset: 0x60

		public 丝丑丒丅与世一丘专() { }

		public int 丙一东丟不专丙丛与(Texture2D 丈丐丑业丘东丆不丒) { }

	}

	private const int 七一不丑东丟上业下; //Field offset: 0x0
	[HideInInspector]
	public GameObject[] resultMergeOriginalGameObjects; //Field offset: 0x20
	[HideInInspector]
	public GameObject resultMergeGameObject; //Field offset: 0x28
	[HideInInspector]
	public string resultMergeTextStats; //Field offset: 0x30
	[HideInInspector]
	public List<LogOfMerge> resultMergeLogs; //Field offset: 0x38
	[HideInInspector]
	public List<String> resultMergeAssetsSaved; //Field offset: 0x40
	[HideInInspector]
	public 丆丒丅丄且丁与不专 mergeMethod; //Field offset: 0x48
	[HideInInspector]
	public OneMeshPerMaterialParams oneMeshPerMaterialParams; //Field offset: 0x50
	[HideInInspector]
	public JustMaterialColorsParams justMaterialColorsParams; //Field offset: 0x58
	[HideInInspector]
	public AllInOneParams allInOneParams; //Field offset: 0x60
	[HideInInspector]
	public OnlyAnima2dMeshes onlyAnima2dMeshes; //Field offset: 0x68
	[HideInInspector]
	public bool compatibilityMode; //Field offset: 0x70
	[HideInInspector]
	public bool combineInactives; //Field offset: 0x71
	[HideInInspector]
	public bool combineOnStart; //Field offset: 0x72
	[HideInInspector]
	public bool convertCombinedMeshToStaticOnStart; //Field offset: 0x73
	[HideInInspector]
	public bool ignoreBlendshapes; //Field offset: 0x74
	[HideInInspector]
	public string nameOfThisMerge; //Field offset: 0x78
	[HideInInspector]
	public List<GameObject> gameObjectsToIgnore; //Field offset: 0x80
	[HideInInspector]
	public bool saveDataInAssets; //Field offset: 0x88
	[HideInInspector]
	public bool savePrefabOfMerge; //Field offset: 0x89
	[HideInInspector]
	public string nameOfPrefabOfMerge; //Field offset: 0x90
	[HideInInspector]
	public bool launchConsoleLogs; //Field offset: 0x98
	[HideInInspector]
	public bool highlightUvVertices; //Field offset: 0x99
	public UnityEvent onCombineMeshs; //Field offset: 0xA0
	public UnityEvent onUndoCombineMeshs; //Field offset: 0xA8

	public SkinnedMeshCombiner() { }

	public void CombineMeshes() { }

	public GameObject ConvertCombinedMeshToStaticMesh() { }

	public GameObject GetCombinedMeshConvertedToStatic() { }

	public SkinnedMeshRenderer GetCombinedMeshSkinnedMeshRenderer() { }

	public bool isCombiendMeshesConvertedToStatic() { }

	public bool isMeshesCombined() { }

	private void Start() { }

	public void UndoCombineMeshes(bool 丑丒丈世丅下丑不丂, bool 不下丕丙丕丅三丟下) { }

	public void UndoConvertCombinedMeshToStaticMesh() { }

	private int 一丁东丝丘万丑丛丈() { }

	private void 一上三且世丛丌丑丄(string 七下丐一丙丘丘丝丗, string 丟东东丟丗丛丝世丐, string 丒东丞丙万丌丝世与) { }

	private void 一丗业与丗丁丙丆丅(Material 七世业丆丘丄三不丆, string 丆专丌丑丂七丟业丈, Texture2D 丌丝丙丝三丒不一丌) { }

	private void 丁与七丟世丙丈丛上() { }

	private void 丂丅丙下三丄下业丈(Exception 上业万丗丐万丁丏专) { }

	private void 丄丞丄丗一且不丈专(string 下丙丝丗与七丂与丙, string 丈专丘丄丈丛东丛丞, GameObject 丄专万丏丙丌七上丌) { }

	private 东丙与专丕丛丆一七 三丌丁丒丙丈丏一丒(东丙丒上与丝丁丏丗 丕上业与业东下丒丅) { }

	private void 上丆丑丏不东三一丛() { }

	private GameObject[] 上丘丒丂且丗业丄业(bool 丅丞且上丂丘上下上, bool 丙丟且不丕不丏丘丏) { }

	private void 下丁丌业丕丄丘下丘(string 丟东东丟丗丛丝世丐, bool 专丙丏丒不三三三与, float 丈丞上万丈丁东专丐) { }

	private bool 丌丑丆丝丙东专丁丈(SkinnedMeshRenderer[] 丑三丅丟且三丘丏丆, bool 丙丟且不丕不丏丘丏) { }

	private void 丌世丙丗丈东丁丙丆(string 丙万七丅与丄一丝丞, 丝丈专业丈丅丙万业 万丈不丏丈一丝丝且) { }

	private int 不一丄丕业丑世世业() { }

	private Material 丏丗丝上三丞丛业丁(Material 七世业丆丘丄三不丆, bool 万丂万丄丌丈东下丅, bool 世万世丏下丌丘丈丛) { }

	private Texture2D 丐丅丝丅丝丟世不丕(Material 丒业丗丈丏与且丏下, string 丘丁丄丛丘丛丅丂与, int 七丝丈丁丟三丆丆丈, int 丘万丁丘丅与不东丟, 东丙丒上与丝丁丏丗 丕上业与业东下丒丅, bool 丅丐丙丙七业丂三丆) { }

	private void 丑丅丁专业丑丈丈业(bool 不下丕丙丕丅三丟下, bool 丑丒丈世丅下丑不丂, bool 三世丛丏专丄丗丒丑) { }

	private void 专专且丄丛丒不丈丑() { }

	private int 专业丅丛丑丐丟丟丝(SkinnedMeshRenderer[] 丑三丅丟且三丘丏丆) { }

	private SkinnedMeshRenderer[] 丗丅丞七丌与丁且丌(GameObject[] 上丕丙东不丛丝丐上) { }

	private int 丗丝万丁下下丕丕丏() { }

	private void 丗丝东万丝丄上万万(string 三东世丆业下丒丟万, string 丐丑丑丗丅且丒东丟, int 丁丁与与丄丐下丗三, DateTime 一丁丅专专与丁丄丑, DateTime 丑丆丒七专业丕丙一, int 丐与下丙丙一丌丛丛, int 丘丞下丑下丕一下一, int 丑丅丟东丕丗不丑且, int 丂丄丈上三丂丕万丗, int 与丞业一丂丛丟丗丆, int 丟丑丁与丟丂丝丌与) { }

	private void 丙丁丞世丒万与上丐(string 下丙丝丗与七丂与丙, object 不七丑丄丄下专与丕, string 世三与丈丒万三丙三, string 一丟丂丑上七丂与不) { }

	private void 丙上不丈业丙万且丟() { }

	private void 业不丅丘丄下东不万() { }

	private int 丛丒丏丛且上丆丝万() { }

	private 丝丑丒丅与世一丘专 东下丛丈丂丗专下丗(Dictionary<Material, 丌丟三丐与丗丂丁业> 丗丕丙丆万丏丐丞丁, int 万丆丛下丙丌丗丝世, int 丕丏一丆丁且一丅上, bool 丅丐丙丙七业丂三丆) { }

	private void 丝丂业丞丆丕专不不() { }

	private Texture2D 丝丘不丕丒丐与东丐(Material 七世业丆丘丄三不丆, string 丆专三三业丕丈世专, int 丗丅不丝万丝丂丁上, int 丟且丗与丙丛七丗万) { }

	private void 丞丆丁丆丌丐丅丒下(GameObject 业丘下丅一一丞丄丆) { }

	private 丅与丄丒丈下丗不与 丟丅丌专丏东丂丞丂(丄业丙丑丙丒丅丏丑[] 丝不万专丂丞丘丕丒, int 万丆丛下丙丌丗丝世, int 丕丏一丆丁且一丅上, bool 丅丐丙丙七业丂三丆) { }

}
