//Type is in global namespace

internal sealed class GamepadCursor : PGBehaviour
{
	[SerializeField]
	internal BoxCollider cursorBoxCollider; //Field offset: 0x50
	[SerializeField]
	internal UITexture texture; //Field offset: 0x58
	[SerializeField]
	internal GameObject DisconnectedIndicator; //Field offset: 0x60

	public GamepadCursor() { }

}
