//Type is in global namespace

public class TankObject : TrainObject
{
	[CompilerGenerated]
	private sealed class 下丅东丕丟丈丁丘丒
	{
		public int placeId; //Field offset: 0x10

		public 下丅东丕丟丈丁丘丒() { }

		internal bool 丞下丗丛万丕丕世丑(ClanTankTurretPoint x) { }

	}

	[CompilerGenerated]
	private sealed class 不一业东上且丅丌丁
	{
		public int placeId; //Field offset: 0x10

		public 不一业东上且丅丌丁() { }

		internal bool 万东且且丟专且东丄(ClanTankMaterialChangePoint x) { }

	}

	[SerializeField]
	internal Transform healthPoint; //Field offset: 0xB8
	private bool 且丝丌丐丏丘丗一丒; //Field offset: 0xC0
	private float 业丒专与丗丆丑三丒; //Field offset: 0xC4
	private float 丆三下丂与专七丁丏; //Field offset: 0xC8
	public GameObject explosionObject; //Field offset: 0xD0
	public GameObject radiusIndication; //Field offset: 0xD8
	[SerializeField]
	internal float indicatorAlpha; //Field offset: 0xE0
	[SerializeField]
	internal MeshRenderer indicatorMeshRenderer; //Field offset: 0xE8
	[SerializeField]
	internal ClanTankTowerHolder towerHolder; //Field offset: 0xF0
	[SerializeField]
	internal List<ClanTankTurretPoint> turretPoints; //Field offset: 0xF8
	[SerializeField]
	internal List<ClanTankMaterialChangePoint> materialPoints; //Field offset: 0x100
	public Material trackMaterial; //Field offset: 0x108
	public float trackSpeed; //Field offset: 0x110
	private bool 与专丄丛七丙业东世; //Field offset: 0x114
	private float 丛丂专丒丛丒业丐丄; //Field offset: 0x118
	private bool 丕丟丏不丄七丂丒丗; //Field offset: 0x11C

	public TankObject() { }

	public ClanTankMaterialChangePoint GetMaterialChangePointByPlaceId(int 丏丂丕丙丗世丂业丛) { }

	private void OnDestroy() { }

	public void SetRadiusIndicatorColor(Color 三丌丄丅丛丌丑丁丘) { }

	private void 一丘丟丏且专丘丞专(string 三上上丒东丘丝一丅, float 与丒丘一丌不万万丘) { }

	internal ClanTankTurretPoint 上且丌万丝丗三丘丈(int 丏丂丕丙丗世丂业丛) { }

	internal void 上丝丞丛丅丈丁丑丏() { }

	protected virtual void 不丞丕业丄下丒与三() { }

	protected virtual void 丑七丕丕七丕世三专() { }

	protected virtual void 专丂七丑丝一不丏上(TramPath 丟不丐三且丒且丙丕) { }

	private void 专业丌丘丙世丈丒丄() { }

	protected virtual void 丗丈丁丒东世丏丝下() { }

	protected virtual void 丙丙业专丒丆丝丅丕(float 三与三丅下丐丂且丁) { }

	protected virtual void 业东丑丅丒万丅丐丛(TramPath 丟不丐三且丒且丙丕) { }

	private void 丞丐且东丝东三丄东() { }

}
