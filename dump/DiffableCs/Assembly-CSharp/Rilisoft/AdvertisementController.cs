namespace Rilisoft;

public sealed class AdvertisementController : MonoBehaviour
{
	internal enum 丏丏丁不下专且丆东 : int
	{
		Idle = 0,
		Checking = 1,
		Disabled = 2,
		Downloading = 3,
		Error = 4,
		Complete = 5,
		Closed = 6,
	}

	private Texture2D 世丅丂业丁丄丑业丑; //Field offset: 0x20
	private UnityWebRequest 丄业丁丝一丕且丈与; //Field offset: 0x28
	private 丏丏丁不下专且丆东 业丑专丛三世丈丞丟; //Field offset: 0x30
	private float 丗丁七丒丌丝与一七; //Field offset: 0x34
	private UnityWebRequest 丑丏丘丕丌不一不丛; //Field offset: 0x38
	public bool updateBanner; //Field offset: 0x40
	public bool updateFromMultiBanner; //Field offset: 0x41

	public Texture2D 丂丄丐丘丟三丏丌丂
	{
		 get { } //Length: 5
	}

	public 丏丏丁不下专且丆东 丏丈世丟丑丑丟丅上
	{
		 get { } //Length: 4
	}

	internal bool 丙丛业丗丄丝丄丞丑
	{
		internal get { } //Length: 22
	}

	public AdvertisementController() { }

	public void Close() { }

	public Texture2D get_AdvertisementTexture() { }

	public 丏丏丁不下专且丆东 get_CurrentState() { }

	private void OnDestroy() { }

	public void Run() { }

	private void Update() { }

	internal bool 丁且万丏丅丁丙丈丘() { }

}
