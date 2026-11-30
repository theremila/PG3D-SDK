//Type is in global namespace

public class PositionHolder : MonoBehaviour
{
	internal class State
	{
		public Vector3[] pos; //Field offset: 0x10
		public Vector3[] scale; //Field offset: 0x18
		public Boolean[] active; //Field offset: 0x20

		public State() { }

	}

	public int state; //Field offset: 0x20
	public GameObject[] obj; //Field offset: 0x28
	public State[] states; //Field offset: 0x30

	public PositionHolder() { }

	[ContextMenu("Correct Load")]
	public void CorrectLoadState() { }

	[ContextMenu("Load")]
	public void LoadState() { }

	public void SetState(int 丗丁丈丒丕三丗东丅) { }

	private void 上世丕丛丂丌丂三一() { }

}
