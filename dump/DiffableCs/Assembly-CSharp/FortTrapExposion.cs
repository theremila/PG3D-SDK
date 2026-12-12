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
	private 下业丏丗丅丁丞丁丂 _typeDead; //Field offset: 0x10C
	[SerializeField]
	private float _poisonDamageMultipier; //Field offset: 0x110
	[SerializeField]
	private float _poisonHitsDelay; //Field offset: 0x114
	[SerializeField]
	private string _nameExplosion; //Field offset: 0x118
	private List<Transform> 丄世与上丙东与丙丈; //Field offset: 0x120

	public FortTrapExposion() { }

	public virtual void DetectedTarget() { }

	public virtual void StartDeactivate() { }

	private void 丄丝丅丈与丟丏丘丘(Vector3 上丁丄东专丅丂丏下) { }

	internal virtual void 上上与丛专丏丒丆业(byte 三丄丛丛丌丂三丂丏, BaseEquipmentController 丘丘丂世丄万丛丏世) { }

	private void 丒丏不丁一不上东一() { }

	private void 丙业丏丆东丘丟业丗(世一世丝三丅丗东丏 丈丟丝丙上丒丙丅丏) { }

}
