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

		internal void 下世丗丘丌三东丑丑(Action a) { }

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

		public void 丁下丐不丟与且下丒(string 丕东丟专且丁丒丁丑) { }

		public void 丆东丟丕丏与丁丒东(string 丕东丟专且丁丒丁丑) { }

		public void 下万丙丕丞丐丅专万(string 丕东丟专且丁丒丁丑) { }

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

	internal enum 万丐丝丌且且专上丄 : int
	{
		General = 0,
		Icons = 1,
		Zones = 2,
		_LastDoNotUse = 3,
	}

	internal enum 丑东丞东丁业丑丈丌 : int
	{
		Once = 0,
		ScreenChange = 1,
		Dynamic = 2,
	}

	internal enum 丒丙丙且东专丝一丙 : int
	{
		Skybox = 1,
		Depth = 3,
		Color = 2,
		Nothing = 4,
	}

	internal enum 且世丙丝东丆丆丒上 : int
	{
		TextureMask = 0,
		ColorMask = 1,
	}

	internal enum 丞丒且丒与丟一丂世 : int
	{
		XZDefault = 0,
		XYSideScroller = 1,
	}

	internal enum 丟专与不上丐三丟丁 : int
	{
		ARGB32 = 5,
		RGB24 = 3,
	}

	public const string VERSION; //Field offset: 0x0
	private static NJGMapBase 丕丘丅且丙一万丞东; //Field offset: 0x0
	private static GameObject 丝丟丁上七丕丙专下; //Field offset: 0x8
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
	public 丑东丞东丁业丑丈丌 renderMode; //Field offset: 0x58
	public bool persistOnLevelLoad; //Field offset: 0x5C
	public bool renderOnLevelLoad; //Field offset: 0x5D
	public bool dontDestroy; //Field offset: 0x5E
	[SerializeField]
	public float dynamicRenderTime; //Field offset: 0x60
	public 丞丒且丒与丟一丂世 orientation; //Field offset: 0x64
	public 万丐丝丌且且专上丄 screen; //Field offset: 0x68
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
	public 丟专与不上丐三丟丁 textureFormat; //Field offset: 0x10C
	[SerializeField]
	public 丒丙丙且东专丝一丙 cameraClearFlags; //Field offset: 0x110
	public Color cameraBackgroundColor; //Field offset: 0x114
	public bool transparentTexture; //Field offset: 0x124
	public bool optimize; //Field offset: 0x125
	public bool generateMipmaps; //Field offset: 0x126
	public int boundsOffset; //Field offset: 0x128
	public int layer; //Field offset: 0x12C
	public List<Action> queue; //Field offset: 0x130
	public Camera mCam; //Field offset: 0x138
	private Vector2 丙丙丅丄一丝业丆丅; //Field offset: 0x140
	private Bounds 丛丏业上一与丌丘丛; //Field offset: 0x148
	[SerializeField]
	private string mWorldName; //Field offset: 0x160
	private string 丕万丄丌丕丝业丞丛; //Field offset: 0x168
	private Vector3 丟业丅七丌丄丟丟丗; //Field offset: 0x170
	private Vector3 丈丏不丂丕丄丗丒丛; //Field offset: 0x17C
	private float 丑丗东丂世丛丐丕丆; //Field offset: 0x188
	private float 丞丕丂七丙丈丐丗丑; //Field offset: 0x18C
	private Thread 丗丏丑丙丅业丏不下; //Field offset: 0x190
	private float 丏业七上丏丞七一丟; //Field offset: 0x198
	private Terrain[] 丅丙丘下丈与丟七上; //Field offset: 0x1A0

	public override bool 丂丙业丑且丁三丘与
	{
		 get { } //Length: 253
	}

	public static GameObject 丄丗三丌丑丐丌丙丞
	{
		 get { } //Length: 196
		 set { } //Length: 86
	}

	public float 丅一丙丞上丅七丈丙
	{
		 get { } //Length: 9
	}

	public String[] 万七世丞万专丝一丝
	{
		 get { } //Length: 475
	}

	public Vector3 上万下丒业专万丏丁
	{
		 get { } //Length: 206
	}

	public static NJGMapBase 上业三三专丝世业世
	{
		 get { } //Length: 391
	}

	public Vector2 丌丘丒丈一丒专丕丞
	{
		 get { } //Length: 143
		 set { } //Length: 8
	}

	public string 丗且且丏与丘与一丗
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	public float 世丏丌下丆丏丗万专
	{
		 get { } //Length: 175
	}

	public float 业七丒丁三丘专不业
	{
		 get { } //Length: 175
	}

	public Vector3 丟丁丆丐不丙一与万
	{
		 get { } //Length: 206
	}

	public NJGMapBase() { }

	private void Awake() { }

	public void CalcBounds() { }

	public static T CreateAsset(string 业丁丘丐丘东丅丒丗) { }

	public void GenerateMap() { }

	public MapItemType Get(string 丐丄丈业丆七丆不丕) { }

	public MapItemType Get(int 丐丄丈业丆七丆不丕) { }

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

	public bool GetAnimateOnAction(int 丐丄丈业丆七丆不丕) { }

	public bool GetAnimateOnVisible(int 丐丄丈业丆七丆不丕) { }

	public int GetArrowDepth(int 丐丄丈业丆七丆不丕) { }

	public int GetArrowSize(int 丐丄丈业丆七丆不丕) { }

	public int GetBorderSize(int 丐丄丈业丆七丆不丕) { }

	public Color GetColor(int 丐丄丈业丆七丆不丕) { }

	public bool GetCustom(int 丐丄丈业丆七丆不丕) { }

	public bool GetCustomArrow(int 丐丄丈业丆七丆不丕) { }

	public bool GetCustomBorder(int 丐丄丈业丆七丆不丕) { }

	public int GetDepth(int 丐丄丈业丆七丆不丕) { }

	public float GetFadeOutAfter(int 丐丄丈业丆七丆不丕) { }

	public bool GetHaveArrow(int 丐丄丈业丆七丆不丕) { }

	public bool GetInteraction(int 丐丄丈业丆七丆不丕) { }

	public String[] GetLevels() { }

	public bool GetLoopAnimation(int 丐丄丈业丆七丆不丕) { }

	public int GetMapItemTypeIndex(string 丐丄丈业丆七丆不丕) { }

	public bool GetRotate(int 丐丄丈业丆七丆不丕) { }

	public int GetSize(int 丐丄丈业丆七丆不丕) { }

	public bool GetUpdatePosition(int 丐丄丈业丆七丆不丕) { }

	public Color GetZoneColor(string 丝下丏丕丆丂万丑上, string 丈业东丞丑且一丆丗) { }

	public String[] GetZones(string 丝下丏丕丆丂万丑上) { }

	public static bool IsInRenderLayers(GameObject 丕世上丌丆丌丑丆且, LayerMask 丄东丁丌不丝丈丗专) { }

	public void set_mapSize(Vector2 丞丟丙丅下万丒丙七) { }

	public void set_worldName(string 丞丟丙丅下万丒丙七) { }

	public static void set_zonesRoot(GameObject 丞丟丙丅下万丒丙七) { }

	public void SetTexture(Texture2D 业丕且万丘丁七丟丟) { }

	private void Start() { }

	public void UpdateBounds() { }

	public void UpdateRenderSize() { }

	private void 三东业丐且不七丝丆() { }

}
