//Type is in global namespace

internal class FortTrapExposion : FortTrap
{
	[Header("Slow Settings")]
	[SerializeField]
	private bool _slowTarget; //Field offset: 0xF8
	[Header("Настройки поствзрыва")]
	public GameObject objectAfterDestroy; //Field offset: 0x100
	public float objectAfterDestroyLifetime; //Field offset: 0x108
	[Header("Настройки эффектов")]
	[SerializeField]
	private 丞丗丄丛七丘世世丕 _typeDead; //Field offset: 0x10C
	[SerializeField]
	private float _poisonDamageMultipier; //Field offset: 0x110
	[SerializeField]
	private float _poisonHitsDelay; //Field offset: 0x114
	[SerializeField]
	private string _nameExplosion; //Field offset: 0x118
	private List<Transform> 上东与丌丆世下丕丝; //Field offset: 0x120

	public FortTrapExposion() { }

	public virtual void DetectedTarget() { }

	public virtual void StartDeactivate() { }

	internal virtual void 丈丂丗丙丆丘万下三(byte 丟丝万丏丟丑丈丗业, BaseEquipmentController 丌丏与丂不丘专不丛) { }

	private void 丈且丅且丄丅丆丝上(东与一丈丄丅丒丟丁 一丙丈丅丑一世丛丑) { }

	private void 丌且丁丈世丕世上丁() { }

	private void 丏丕东丏一丗丒与专(Vector3 三三丟丝丕丝上丕专) { }

}
