//Type is in global namespace

internal class ProgressViewEntry
{
	[SerializeField]
	internal int progressID; //Field offset: 0x10
	[SerializeField]
	internal List<GameObject> progressView; //Field offset: 0x18

	public ProgressViewEntry() { }

}
