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
	protected UISprite 三丟丛丙丄专不三世; //Field offset: 0x38
	protected float 丑下与三丂业不下丙; //Field offset: 0x40
	protected int 丘丙东丏且业丟丘丛; //Field offset: 0x44
	protected bool 业丈丅丛丄丂下丕丆; //Field offset: 0x48
	protected List<String> 丈与丕下丅丛上丑上; //Field offset: 0x50

	public int 丂丐丌专丟丌上上专
	{
		 get { } //Length: 60
	}

	public bool 丌不丄万丈丙专丆丟
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public string 丑世丐丅且下丘丄业
	{
		 get { } //Length: 5
		 set { } //Length: 69
	}

	public int 专丏丏专下丈丈世世
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public bool 丕下丈上丁下丁七丟
	{
		 get { } //Length: 5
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

	public void set_framesPerSecond(int 丞丟丙丅下万丒丙七) { }

	public void set_loop(bool 丞丟丙丅下万丒丙七) { }

	public void set_namePrefix(string 丞丟丙丅下万丒丙七) { }

	protected override void Start() { }

	protected override void Update() { }

}
