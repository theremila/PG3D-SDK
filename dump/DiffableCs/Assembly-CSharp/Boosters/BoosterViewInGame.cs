namespace Boosters;

internal sealed class BoosterViewInGame : PGBehaviour
{
	[SerializeField]
	private GameObject _holder; //Field offset: 0x50
	[SerializeField]
	private GameObject _expBoosterGO; //Field offset: 0x58
	[SerializeField]
	private UIBasicSprite _expBoosterTexture; //Field offset: 0x60

	public BoosterViewInGame() { }

	private void OnEnable() { }

}
