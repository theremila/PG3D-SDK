//Type is in global namespace

[AddComponentMenu("NGUI/UI/Sprite Animation")]
[ExecuteInEditMode]
[RequireComponent(typeof(UISprite))]
public class UISpriteAnimation : MonoBehaviour
{
	[HideInInspector]
	[SerializeField]
	protected int mFPS; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	protected string mPrefix; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	protected bool mLoop; //Field offset: 0x30
	[HideInInspector]
	[SerializeField]
	protected bool mSnap; //Field offset: 0x31
	protected UISprite 丆丝丞丄专业且丄与; //Field offset: 0x38
	protected float 丈业三下丆丏丆丝一; //Field offset: 0x40
	protected int 丏下丂且且不丙下七; //Field offset: 0x44
	protected bool 丕丁上丄丅万丏丌丌; //Field offset: 0x48
	protected List<String> 丁丈丆专丟与万业下; //Field offset: 0x50

	public string 一丞七业业万丙业丞
	{
		 get { } //Length: 5
		 set { } //Length: 69
	}

	public int 丈丝下丞丂东世丅丆
	{
		 get { } //Length: 60
	}

	public bool 丏丕与七丅丕万丒万
	{
		 get { } //Length: 5
	}

	public bool 丝丒丛丏不东丐丁丐
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public int 丟万丗丅丙不丂万不
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public UISpriteAnimation() { }

	public int get_frames() { }

	public int get_framesPerSecond() { }

	public bool get_isPlaying() { }

	public bool get_loop() { }

	public string get_namePrefix() { }

	public void Pause() { }

	public void Play() { }

	public void RebuildSpriteList() { }

	public void ResetToBeginning() { }

	public void set_framesPerSecond(int 丞丟丟上七丗不下丐) { }

	public void set_loop(bool 丞丟丟上七丗不下丐) { }

	public void set_namePrefix(string 丞丟丟上七丗不下丐) { }

	protected override void Start() { }

	protected override void Update() { }

}
