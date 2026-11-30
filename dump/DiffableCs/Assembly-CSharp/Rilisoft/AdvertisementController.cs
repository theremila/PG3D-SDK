namespace Rilisoft;

public sealed class AdvertisementController : MonoBehaviour
{
	internal enum 丌三丞世丂丈不丌专 : int
	{
		Idle = 0,
		Checking = 1,
		Disabled = 2,
		Downloading = 3,
		Error = 4,
		Complete = 5,
		Closed = 6,
	}

	private Texture2D 三丘丆万业世丝世丅; //Field offset: 0x20
	private UnityWebRequest 丒东丌三丑三丕万专; //Field offset: 0x28
	private 丌三丞世丂丈不丌专 丈不专丝专丈丕丅三; //Field offset: 0x30
	private float 东丑专不上且丒丕下; //Field offset: 0x34
	private UnityWebRequest 丘丙丅丏丙三且丞三; //Field offset: 0x38
	public bool updateBanner; //Field offset: 0x40
	public bool updateFromMultiBanner; //Field offset: 0x41

	internal bool 下丛丏丑丕丗丂丗丞
	{
		internal get { } //Length: 22
	}

	public Texture2D 业七一世丘东丘东上
	{
		 get { } //Length: 5
	}

	public 丌三丞世丂丈不丌专 丛丅丏万丁丌世丒世
	{
		 get { } //Length: 4
	}

	public AdvertisementController() { }

	public void Close() { }

	public Texture2D get_AdvertisementTexture() { }

	public 丌三丞世丂丈不丌专 get_CurrentState() { }

	private void OnDestroy() { }

	public void Run() { }

	private void Update() { }

	internal bool 丌东世且业丟业丂丄() { }

}
