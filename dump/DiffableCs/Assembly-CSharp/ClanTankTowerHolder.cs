//Type is in global namespace

internal sealed class ClanTankTowerHolder : PGBehaviour
{
	[SerializeField]
	internal Transform towerBoneForRotate; //Field offset: 0x50
	[SerializeField]
	internal Transform gunBoneForRotate; //Field offset: 0x58

	public ClanTankTowerHolder() { }

}
