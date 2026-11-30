namespace Boosters;

internal sealed class GemsHarvesterViewInGame : PGBehaviour
{
	[SerializeField]
	private GameObject _holder; //Field offset: 0x50
	[SerializeField]
	private GameObject _gemsHarvesterGO; //Field offset: 0x58
	[SerializeField]
	private UIBasicSprite _gemsHarvesterTexture; //Field offset: 0x60

	public GemsHarvesterViewInGame() { }

	private void OnEnable() { }

}
