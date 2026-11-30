//Type is in global namespace

internal sealed class TurretControllerScene_Laser : TurretControllerScene_Tower
{
	[Header("Laser settings")]
	[SerializeField]
	private AudioClip shotClip; //Field offset: 0x2A0
	[SerializeField]
	private Transform shotPoint; //Field offset: 0x2A8
	[SerializeField]
	private Transform shotPoint2; //Field offset: 0x2B0
	[SerializeField]
	private GameObject[] gunFlashes; //Field offset: 0x2B8
	[SerializeField]
	private string rayName; //Field offset: 0x2C0

	public TurretControllerScene_Laser() { }

	protected virtual void 丟丗丁丒丑一丏丟不() { }

}
