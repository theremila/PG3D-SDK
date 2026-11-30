//Type is in global namespace

internal sealed class FortTrapClasterExplosion : FortTrapExposion
{
	[Header("Настройки кластерных бомб")]
	[SerializeField]
	private int clusterCount; //Field offset: 0x128
	[SerializeField]
	private Transform clusterBombPoint; //Field offset: 0x130
	[SerializeField]
	private GameObject clusterPrefab; //Field offset: 0x138
	[SerializeField]
	private float clusterBombSpeed; //Field offset: 0x140
	[SerializeField]
	private float offsetMultiplier; //Field offset: 0x144

	public FortTrapClasterExplosion() { }

	public virtual void StartDeactivate() { }

	private void 与丁业丆东丙七丐丟() { }

	private void 丑丌丛上丄丑丝一丒(Vector3 丁下三世万东业丟丏) { }

}
