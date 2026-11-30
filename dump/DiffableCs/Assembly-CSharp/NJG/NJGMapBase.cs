namespace NJG;

[ExecuteInEditMode]
public class NJGMapBase : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<Action> <>9__99_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丞万业东丕丕与丈丄(Action a) { }

	}

	internal class MapItemType
	{
		public bool enableInteraction; //Field offset: 0x10
		public string type; //Field offset: 0x18
		public string sprite; //Field offset: 0x20
		public string selectedSprite; //Field offset: 0x28
		public bool useCustomSize; //Field offset: 0x30
		public bool useCustomArrowSize; //Field offset: 0x31
		public bool useCustomBorderSize; //Field offset: 0x32
		public int size; //Field offset: 0x34
		public int sizeArrow; //Field offset: 0x38
		public int borderSize; //Field offset: 0x3C
		public Color color; //Field offset: 0x40
		public bool animateOnVisible; //Field offset: 0x50
		public bool showOnAction; //Field offset: 0x51
		public bool loopAnimation; //Field offset: 0x52
		public float fadeOutAfterDelay; //Field offset: 0x54
		public bool rotate; //Field offset: 0x58
		public bool updatePosition; //Field offset: 0x59
		public bool haveArrow; //Field offset: 0x5A
		public string arrowSprite; //Field offset: 0x60
		public bool folded; //Field offset: 0x68
		public int depth; //Field offset: 0x6C
		public bool deleteRequest; //Field offset: 0x70
		public int arrowDepth; //Field offset: 0x74

		public MapItemType() { }

		public void 七丝丅丄与丟丌丘丞(string 不丟丅上丒丄丛丐丆) { }

		public void 丐业丌万三丘丄丈七(string 不丟丅上丒丄丛丐丆) { }

		public void 东七专丅丈不上七一(string 不丟丅上丒丄丛丐丆) { }

	}

	internal class MapLevel
	{
		public string level; //Field offset: 0x10
		public List<MapZone> zones; //Field offset: 0x18
		public bool folded; //Field offset: 0x20
		public bool itemsFolded; //Field offset: 0x21
		public bool deleteRequest; //Field offset: 0x22

		public MapLevel() { }

	}

	internal class MapZone
	{
		public string type; //Field offset: 0x10
		public Color color; //Field offset: 0x18
		public float fadeOutAfterDelay; //Field offset: 0x28
		public bool folded; //Field offset: 0x2C
		public int depth; //Field offset: 0x30
		public bool deleteRequest; //Field offset: 0x34

		public MapZone() { }

	}

	internal enum 丈一万上丕丞丝丐丙 : int
	{
		TextureMask = 0,
		ColorMask = 1,
	}

	internal enum 丒丙丕七专七丆三丑 : int
	{
		General = 0,
		Icons = 1,
		Zones = 2,
		_LastDoNotUse = 3,
	}

	internal enum 业丐丒丆丂丏专万丅 : int
	{
		ARGB32 = 5,
		RGB24 = 3,
	}

	internal enum 丛上下丅业上不万七 : int
	{
		Skybox = 1,
		Depth = 3,
		Color = 2,
		Nothing = 4,
	}

	internal enum 丝与一丈丘上丈丁业 : int
	{
		Once = 0,
		ScreenChange = 1,
		Dynamic = 2,
	}

	internal enum 丟丏七业丝不万万丏 : int
	{
		XZDefault = 0,
		XYSideScroller = 1,
	}

	public const string VERSION; //Field offset: 0x0
	private static NJGMapBase 丐不丂丘丂丝丕丒丆; //Field offset: 0x0
	private static GameObject 丅丏丞世丘丄丏业丑; //Field offset: 0x8
	[SerializeField]
	public UIMiniMapBase miniMap; //Field offset: 0x20
	[SerializeField]
	public UIWorldMapBase worldMap; //Field offset: 0x28
	public Action<String> onWorldNameChanged; //Field offset: 0x30
	[SerializeField]
	public Color zoneColor; //Field offset: 0x38
	public List<MapItemType> mapItems; //Field offset: 0x48
	public List<MapLevel> levels; //Field offset: 0x50
	[SerializeField]
	public 丝与一丈丘上丈丁业 renderMode; //Field offset: 0x58
	public bool persistOnLevelLoad; //Field offset: 0x5C
	public bool renderOnLevelLoad; //Field offset: 0x5D
	public bool dontDestroy; //Field offset: 0x5E
	[SerializeField]
	public float dynamicRenderTime; //Field offset: 0x60
	public 丟丏七业丝不万万丏 orientation; //Field offset: 0x64
	public 丒丙丕七专七丆三丑 screen; //Field offset: 0x68
	[SerializeField]
	public LayerMask renderLayers; //Field offset: 0x6C
	[SerializeField]
	public LayerMask boundLayers; //Field offset: 0x70
	public int iconSize; //Field offset: 0x74
	public int borderSize; //Field offset: 0x78
	public int arrowSize; //Field offset: 0x7C
	public float updateListFrequency; //Field offset: 0x80
	public float updatePositionFrequency; //Field offset: 0x84
	public float updateMapPositionFrequency; //Field offset: 0x88
	[SerializeField]
	public Vector3 customBounds; //Field offset: 0x8C
	public Vector3 customBoundsCenter; //Field offset: 0x98
	[SerializeField]
	public Bounds bounds; //Field offset: 0xA4
	public float miniMapZoom; //Field offset: 0xBC
	public float worldMapZoom; //Field offset: 0xC0
	public float miniMapTextMultiplier; //Field offset: 0xC4
	[SerializeField]
	public float pixelSize; //Field offset: 0xC8
	public bool typesFolded; //Field offset: 0xCC
	public bool zonesFolded; //Field offset: 0xCD
	public Texture2D mapTexture; //Field offset: 0xD0
	public Texture2D userMapTexture; //Field offset: 0xD8
	public bool runtimeGeneration; //Field offset: 0xE0
	public bool generateAtStart; //Field offset: 0xE1
	public Camera cameraFrustum; //Field offset: 0xE8
	public Color cameraFrustumColor; //Field offset: 0xF0
	public bool useTextureGenerated; //Field offset: 0x100
	[SerializeField]
	public FilterMode mapFilterMode; //Field offset: 0x104
	[SerializeField]
	public TextureWrapMode mapWrapMode; //Field offset: 0x108
	[SerializeField]
	public 业丐丒丆丂丏专万丅 textureFormat; //Field offset: 0x10C
	[SerializeField]
	public 丛上下丅业上不万七 cameraClearFlags; //Field offset: 0x110
	public Color cameraBackgroundColor; //Field offset: 0x114
	public bool transparentTexture; //Field offset: 0x124
	public bool optimize; //Field offset: 0x125
	public bool generateMipmaps; //Field offset: 0x126
	public int boundsOffset; //Field offset: 0x128
	public int layer; //Field offset: 0x12C
	public List<Action> queue; //Field offset: 0x130
	public Camera mCam; //Field offset: 0x138
	private Vector2 丂丅与七且万丞不业; //Field offset: 0x140
	private Bounds 下丏丒丘专丟丅七三; //Field offset: 0x148
	[SerializeField]
	private string mWorldName; //Field offset: 0x160
	private string 上世与一丝与专万丐; //Field offset: 0x168
	private Vector3 丅业丕丏丗丟下不丕; //Field offset: 0x170
	private Vector3 七不三一丘三万丒丞; //Field offset: 0x17C
	private float 七丑丏丄丐且三丕丞; //Field offset: 0x188
	private float 丑丕与不丗一下一且; //Field offset: 0x18C
	private Thread 丞丆三丏丑丈丝七丛; //Field offset: 0x190
	private float 丐丑丛丆世东丛专业; //Field offset: 0x198
	private Terrain[] 下丝丂丞丏且丐下丙; //Field offset: 0x1A0

	public String[] 一专业丅专丈丌东丗
	{
		 get { } //Length: 475
	}

	public Vector3 七丈丗专东丈丝世丂
	{
		 get { } //Length: 206
	}

	public Vector3 三一丝丌业丛丌丝丟
	{
		 get { } //Length: 206
	}

	public override bool 上专丆一专与丕下丗
	{
		 get { } //Length: 253
	}

	public static NJGMapBase 下万丝丛业丁一丕丁
	{
		 get { } //Length: 391
	}

	public string 不丄丙丒丄三丟丑东
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	public float 丑丏丅下世专丙七一
	{
		 get { } //Length: 175
	}

	public float 丑丙丂丑上丄与丛丌
	{
		 get { } //Length: 9
	}

	public static GameObject 丘丙丏丗丟丄万且不
	{
		 get { } //Length: 196
		 set { } //Length: 86
	}

	public Vector2 东七业丒且上世丗丘
	{
		 get { } //Length: 143
		 set { } //Length: 8
	}

	public float 丞丛丌与丕丟丞丏丕
	{
		 get { } //Length: 175
	}

	public NJGMapBase() { }

	private void Awake() { }

	public void CalcBounds() { }

	public static T CreateAsset(string 丌专丕丅丐丞万丝丗) { }

	public void GenerateMap() { }

	public MapItemType Get(string 专万丁丌且丌万丟丘) { }

	public MapItemType Get(int 专万丁丌且丌万丟丘) { }

	public float get_aspect() { }

	public float get_elapsed() { }

	public static NJGMapBase get_instance() { }

	public override bool get_isMouseOver() { }

	public Vector3 get_mapEulers() { }

	public String[] get_mapItemTypes() { }

	public Vector3 get_mapOrigin() { }

	public Vector2 get_mapSize() { }

	public float get_ortoSize() { }

	public string get_worldName() { }

	public static GameObject get_zonesRoot() { }

	public bool GetAnimateOnAction(int 专万丁丌且丌万丟丘) { }

	public bool GetAnimateOnVisible(int 专万丁丌且丌万丟丘) { }

	public int GetArrowDepth(int 专万丁丌且丌万丟丘) { }

	public int GetArrowSize(int 专万丁丌且丌万丟丘) { }

	public int GetBorderSize(int 专万丁丌且丌万丟丘) { }

	public Color GetColor(int 专万丁丌且丌万丟丘) { }

	public bool GetCustom(int 专万丁丌且丌万丟丘) { }

	public bool GetCustomArrow(int 专万丁丌且丌万丟丘) { }

	public bool GetCustomBorder(int 专万丁丌且丌万丟丘) { }

	public int GetDepth(int 专万丁丌且丌万丟丘) { }

	public float GetFadeOutAfter(int 专万丁丌且丌万丟丘) { }

	public bool GetHaveArrow(int 专万丁丌且丌万丟丘) { }

	public bool GetInteraction(int 专万丁丌且丌万丟丘) { }

	public String[] GetLevels() { }

	public bool GetLoopAnimation(int 专万丁丌且丌万丟丘) { }

	public int GetMapItemTypeIndex(string 专万丁丌且丌万丟丘) { }

	public bool GetRotate(int 专万丁丌且丌万丟丘) { }

	public int GetSize(int 专万丁丌且丌万丟丘) { }

	public bool GetUpdatePosition(int 专万丁丌且丌万丟丘) { }

	public Color GetZoneColor(string 专丗丘一丏丈丌东丌, string 丒丁丞万丅丏万且丘) { }

	public String[] GetZones(string 专丗丘一丏丈丌东丌) { }

	public static bool IsInRenderLayers(GameObject 且丄丐丄丒丌东丙万, LayerMask 三不丂丂丏三丑万一) { }

	public void set_mapSize(Vector2 丞丟丟上七丗不下丐) { }

	public void set_worldName(string 丞丟丟上七丗不下丐) { }

	public static void set_zonesRoot(GameObject 丞丟丟上七丗不下丐) { }

	public void SetTexture(Texture2D 丁东丆丐万丌丅丝且) { }

	private void Start() { }

	public void UpdateBounds() { }

	public void UpdateRenderSize() { }

	private void 丗丛丆丌世上丘丅三() { }

}
