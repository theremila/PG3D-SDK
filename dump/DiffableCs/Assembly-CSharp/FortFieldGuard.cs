//Type is in global namespace

internal sealed class FortFieldGuard : PGBehaviour
{
	[SerializeField]
	private CharacterInterfaceV2 character; //Field offset: 0x50
	[SerializeField]
	private string avatarName; //Field offset: 0x58
	[SerializeField]
	private string weaponName; //Field offset: 0x60

	public FortFieldGuard() { }

	private void Start() { }

}
