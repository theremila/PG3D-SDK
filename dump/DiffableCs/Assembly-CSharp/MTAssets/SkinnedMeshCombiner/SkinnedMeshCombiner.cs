namespace MTAssets.SkinnedMeshCombiner;

public class SkinnedMeshCombiner : MonoBehaviour
{
	internal class AllInOneParams
	{
		public Material materialToUse; //Field offset: 0x10
		public 丁专丞上不下世丆丟 atlasResolution; //Field offset: 0x18
		public 世不丆丞且丝丝且丅 mipMapEdgesSize; //Field offset: 0x1C
		public 丘不丁丝世丙三世上 atlasPadding; //Field offset: 0x20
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
		public 丝丈七世丑丗丁与下 logType; //Field offset: 0x18

		public LogOfMerge(string 且丒丒且丛丐丈丘不, 丝丈七世丑丗丁与下 丂丂丗丟丗丑上丛丌) { }

	}

	internal class OneMeshPerMaterialParams
	{
		public bool mergeOnlyEqualRootBones; //Field offset: 0x10

		public OneMeshPerMaterialParams() { }

	}

	internal class OnlyAnima2dMeshes
	{
		public 丁专丞上不下世丆丟 atlasResolution; //Field offset: 0x10

		public OnlyAnima2dMeshes() { }

	}

	internal enum 丁丁丐与丟下丐业与 : int
	{
		OneMeshPerMaterial = 0,
		AllInOne = 1,
		JustMaterialColors = 2,
		OnlyAnima2dMeshes = 3,
	}

	internal enum 丁专丞上不下世丆丟 : int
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

	internal enum 丁丝不丑丗丟丒上丗 : int
	{
		UseQualitySettings = 0,
		Bad = 1,
		Good = 2,
		VeryGood = 3,
	}

	private class 丂丁丙丄丞专下一丂
	{
		public Texture2D 下丟丞丈丁万不丒丅; //Field offset: 0x10
		public int 世丂丝丙下一万不丅; //Field offset: 0x18
		public Vector2[] 丅一丂东丞丟丘东丟; //Field offset: 0x20

		public 丂丁丙丄丞专下一丂() { }

	}

	private class 丂丘丂三丈与业丄上
	{
		public string 丕七丑不丂丈专丄丒; //Field offset: 0x10
		public Color 下三东上丆三丘丟丈; //Field offset: 0x18

		public 丂丘丂三丈与业丄上(string 丕七丑不丂丈专丄丒, Color 下三东上丆三丘丟丈) { }

	}

	private class 丌一上丄丂丐与丄丒
	{
		public Texture2D 丛丐丝丁丏丆且丌不; //Field offset: 0x10
		public Texture2D 丌丕丐下业不丅丛丛; //Field offset: 0x18
		public Texture2D 与且丙丈丌不丆丁丈; //Field offset: 0x20
		public Texture2D 丒与专下丏丛丂丄不; //Field offset: 0x28
		public Texture2D 丙丝丆丟丘丒丅丈不; //Field offset: 0x30
		public Texture2D 东上上丈丝丒丑七丂; //Field offset: 0x38
		public Texture2D 不丑七丛丅丛丆丟丘; //Field offset: 0x40
		public Texture2D 下丄东业丁七上专专; //Field offset: 0x48
		public Texture2D 不一丝且丌丟丌丑丁; //Field offset: 0x50

		public 丌一上丄丂丐与丄丒() { }

	}

	private class 丑丘三不丌丈东丗丂
	{
		public Texture2D 丟丑丕丘丞丕丆丑丟; //Field offset: 0x10
		public Texture2D 下丆七丏丁一丘丏丑; //Field offset: 0x18
		public Texture2D 与与丄不一丝丅七三; //Field offset: 0x20
		public Texture2D 丗上丈三丝上三丄万; //Field offset: 0x28
		public Texture2D 丄上丏世一丗丛丂丈; //Field offset: 0x30
		public Texture2D 丏三丄丏下丏与丝丘; //Field offset: 0x38
		public Texture2D 丐丘丄丌不下下专丄; //Field offset: 0x40
		public Texture2D 万丄万万下丛丐丐上; //Field offset: 0x48
		public Texture2D 下丐三七不丕东丞丙; //Field offset: 0x50
		public Rect[] 七丘三东七上三与丟; //Field offset: 0x58
		public Texture2D[] 下丞丅丈三丒丌丒丒; //Field offset: 0x60

		public 丑丘三不丌丈东丗丂() { }

		public int 丄丏丒三万丕丐丝丛(Texture2D 丅东不丄与丕丗一丌) { }

	}

	private class 丗与丌七丂一丝丛丄
	{
		public Material 丒丐丘丞七丅丁丙丛; //Field offset: 0x10
		public Vector2Int 上丙专丆丘丞丄与丏; //Field offset: 0x18
		public 丌一上丄丂丐与丄丒 丁丅一丝丈丛丐且丙; //Field offset: 0x20
		public int 世丂丝丙下一万不丅; //Field offset: 0x28
		public Vector2[] 丅一丂东丞丟丘东丟; //Field offset: 0x30

		public 丗与丌七丂一丝丛丄() { }

	}

	private enum 世下丕丏下一丗七下 : int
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

	internal enum 世不丆丞且丝丝且丅 : int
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

	private class 世丕丂上下上不不万
	{
		public Transform 丑丛万专丌丙丘世丂; //Field offset: 0x10
		public SkinnedMeshRenderer 东丐丘东丒丟七万七; //Field offset: 0x18
		public int 东丁业且世三丄万丈; //Field offset: 0x20

		public 世丕丂上下上不不万(Transform 丑丛万专丌丙丘世丂, SkinnedMeshRenderer 东丐丘东丒丟七万七, int 东丁业且世三丄万丈) { }

	}

	internal enum 丘不丁丝世丙三世上 : int
	{
		Pixels0x0 = 0,
		Pixels2x2 = 1,
		Pixels4x4 = 2,
		Pixels8x8 = 3,
		Pixels16x16 = 4,
	}

	private class 丙不与且与丗丙丌不
	{
		public Texture2D 丈丈一丂丂丁下丞丘; //Field offset: 0x10
		public Rect[] 七丘三东七上三与丟; //Field offset: 0x18
		public Texture2D[] 丆世丂丑丂丂业丛上; //Field offset: 0x20

		public 丙不与且与丗丙丌不() { }

		public int 丄丏丒三万丕丐丝丛(Texture2D 丅东不丄与丕丗一丌) { }

	}

	internal enum 丝丈七世丑丗丁与下 : int
	{
		Assert = 0,
		Error = 1,
		Exception = 2,
		Log = 3,
		Warning = 4,
	}

	private class 丝丑世丈丌业东万且
	{
		public Matrix4x4 丙东丒丞丙丞丒丝丗; //Field offset: 0x10
		public Mesh 丑丐丏下东下不丕下; //Field offset: 0x50
		public Transform[] 丐三丝丕丟一丝丆东; //Field offset: 0x58
		public Matrix4x4[] 丕丅丏丂东下一丘七; //Field offset: 0x60
		public Material 七丏丗丈丒丑与丗丏; //Field offset: 0x68

		public 丝丑世丈丌业东万且(Matrix4x4 丙东丒丞丙丞丒丝丗, Mesh 丑丐丏下东下不丕下, Transform[] 丐三丝丕丟一丝丆东, Matrix4x4[] 丕丅丏丂东下一丘七, Material 七丏丗丈丒丑与丗丏) { }

	}

	private const int 丌丌丝丗丂上丞且丒; //Field offset: 0x0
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
	public 丁丁丐与丟下丐业与 mergeMethod; //Field offset: 0x48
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

	public void UndoCombineMeshes(bool 丛丒三丞与上丟专丗, bool 万丞三丞丆不丌不不) { }

	public void UndoConvertCombinedMeshToStaticMesh() { }

	private int 一丆丌不东丛丄且丅(SkinnedMeshRenderer[] 三丛丕业丘丌业丌专) { }

	private int 一三丌万丝丝丛丌且() { }

	private Texture2D 一东与丒丘丅丕丒一(Material 丝与丆下丆七丛丈丟, string 万丝丑业丘不不与丙, int 丘丒下丛丒丂丅丄丐, int 丂丈丛世丒丟丐一不) { }

	private void 丁一下丕丞丙丈万丞(Exception 丆丁丏上丙东丐丞丗) { }

	private void 丁丆一下且丂丘丞且() { }

	private 丂丘丂三丈与业丄上 丁丗丄丞丅万与下丁(世下丕丏下一丗七下 丒下丂东丅东丌上东) { }

	private SkinnedMeshRenderer[] 丂丘丄万丑丗三丛丗(GameObject[] 业业丆丕丐万丂丞丞) { }

	private void 丄且万丐丒下世丆丈(string 七丗不下丒七七业丐, bool 且三丆丈丙丏东丏业, float 丈丟丌丞丕丛东丛丄) { }

	private void 丅丘丏上一丁丝丆丏(string 丘丈不丞七丑丏丑世, string 万世丛丛上不不丁下, int 丟丄丗丗不丑丘丕万, DateTime 丕丕丐丑丑万丁且丂, DateTime 丆丁丙业丗丂丘丛丈, int 丄世丝丈丕不专东一, int 万东七丑丈丒丄丈丄, int 丈丙不世业一不丆丌, int 不丕丒丈丐上丗丛丏, int 丟东丈一下丈丆丂下, int 万一丙与业丙下业丐) { }

	private Material 万丗丟丛丒丛丅丐世(Material 丝与丆下丆七丛丈丟, bool 万丝丙万且下七丅丞, bool 万东丑且且丄不专与) { }

	private void 丈丆丆丕且丛下丆三() { }

	private void 三专与丈万业丏东丏(string 丆且丌丗丆丏丂三不, string 丟丅上丕丟丌世丛丐, GameObject 下丑丝丒丙丏丈下业) { }

	private void 上丘丈丛丒丆丙与且(bool 万丞三丞丆不丌不不, bool 丛丒三丞与上丟专丗, bool 丐上丁丟且丞丂万上) { }

	private Texture2D 下下与世丗丄丄七丑(Material 丐丂丟丙丙丏丈丒业, string 业丌丝丂上三丂丕不, int 丅丆丈七丏丄上且三, int 世丁丐专丙专丒丗丐, 世下丕丏下一丗七下 丒下丂东丅东丌上东, bool 不丐丂与丒上三专丄) { }

	private void 下丑丟且专丒丟三丕(Material 丝与丆下丆七丛丈丟, string 丂丈丞与丄专下丛东, Texture2D 丛丏万万丈丏下丈且) { }

	private void 下丒丘丟下丞三不丐() { }

	private void 不丁丗丟三丏丂上一() { }

	private void 与丘与世世业丝丐业(string 丆且丌丗丆丏丂三不, object 丏丝丗一丈丟丄上丒, string 丕丞丏丆万三丐三丗, string 专丗丝丁七丈不丗万) { }

	private bool 丐且东丒丆丑三万与(SkinnedMeshRenderer[] 三丛丕业丘丌业丌专, bool 丅丟东丈万世万与三) { }

	private void 丒丈一丘专丌上丆丌() { }

	private 丙不与且与丗丙丌不 丗丄丄丅丁丆丛丗世(丂丁丙丄丞专下一丂[] 丗丞七世万丑丝丒丘, int 且万丄业丛世丕不丂, int 丟丟三丞三万与且下, bool 不丐丂与丒上三专丄) { }

	private GameObject[] 丗不丛丐万与丒丌丁(bool 丙丛专丕丄世世丑丂, bool 丅丟东丈万世万与三) { }

	private void 丗丝丏丏丌丛丘丄七(string 丅丅丂与丐丌丆且七, string 七丗不下丒七七业丐, string 丐丁丂万丒丙且丞万) { }

	private int 世上世丌业三丌丟丛() { }

	private void 丘万丐专七丕丝丅丁(GameObject 东丞丞丛世丞不丑丌) { }

	private 丑丘三不丌丈东丗丂 丙三丌丛丛一丕丝丐(Dictionary<Material, 丌一上丄丂丐与丄丒> 丁丅一丝丈丛丐且丙, int 且万丄业丛世丕不丂, int 丟丟三丞三万与且下, bool 不丐丂与丒上三专丄) { }

	private int 东丒丒丛丄下且丘与() { }

	private int 东丒丞丝专丆三丏丞() { }

	private void 东丕丗丏丛丁且不丒(string 且丒丒且丛丐丈丘不, 丝丈七世丑丗丁与下 丂丂丗丟丗丑上丛丌) { }

	private void 丝丏与世丌上丞下与() { }

}
