//Type is in global namespace

internal sealed class DominationSpawnPoint : PlayerSpawnPoint
{
	[SerializeField]
	internal DominationPoint[] capturedPoints; //Field offset: 0x50

	public DominationSpawnPoint() { }

}
