//Type is in global namespace

internal sealed class FortTrapBarrel : FortTrap
{
	[SerializeField]
	private 丒世丐丟丄且丝丙丛 _poisenType; //Field offset: 0xF8
	[SerializeField]
	private float _percentDamage; //Field offset: 0xFC
	[SerializeField]
	private int _ticks; //Field offset: 0x100
	[SerializeField]
	private string _nameExplosion; //Field offset: 0x108

	public FortTrapBarrel() { }

	public virtual void DetectedTarget() { }

	public virtual bool IsEnemyTo(Player_move_c 丝丆丈丌丟丄丑下丌) { }

	public virtual void StartDeactivate() { }

	private void 一丕专丑丘丞与三丏() { }

	private void 丂丁丒丝万专丕上业() { }

	internal virtual void 丈丂丗丙丆丘万下三(byte 丟丝万丏丟丑丈丗业, BaseEquipmentController 丌丏与丂不丘专不丛) { }

	private void 丌且丁丈世丕世上丁() { }

}
