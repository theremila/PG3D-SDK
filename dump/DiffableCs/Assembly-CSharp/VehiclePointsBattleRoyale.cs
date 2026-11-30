//Type is in global namespace

public class VehiclePointsBattleRoyale
{
	public string nameLocation; //Field offset: 0x10
	public PointChestBattleRoyale[] points; //Field offset: 0x18
	[SerializeField]
	internal VehicleController[] vehicles; //Field offset: 0x20

	public VehiclePointsBattleRoyale() { }

}
