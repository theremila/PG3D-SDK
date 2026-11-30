//Type is in global namespace

internal sealed class VideoPlayerForFrame : MonoBehaviour
{
	public VideoPlayer Player; //Field offset: 0x20
	[Header("Индекс рамки в системе итемов")]
	public int FrameItemIndex; //Field offset: 0x28

	public VideoPlayerForFrame() { }

}
