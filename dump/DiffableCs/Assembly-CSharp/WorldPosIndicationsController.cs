//Type is in global namespace

internal class WorldPosIndicationsController : MonoBehaviour
{
	internal static WorldPosIndicationsController 下万丝丛业丁一丕丁; //Field offset: 0x0
	[SerializeField]
	private Transform baseItemsRoot; //Field offset: 0x20
	[SerializeField]
	private Transform createdItemsRoot; //Field offset: 0x28
	private Dictionary<Type, GameObject> 业丌万一丅丈丄七丄; //Field offset: 0x30
	internal Texture[] 专三丞万万东上丑丛; //Field offset: 0x38
	public Texture markEnemyTexture; //Field offset: 0x40
	internal Dictionary<Int32, Texture> 专丁丕一丛丁与丒一; //Field offset: 0x48

	public WorldPosIndicationsController() { }

	private void Awake() { }

	public T CreateItem() { }

	public void HideItems() { }

	private void OnDestroy() { }

	public void RemoveItem(ref WorldPosIndicationItem 世丅丐丆丘业丂丒丂) { }

	public void ShowItems() { }

	internal Texture 丁丝丑丁丙东七丛且(int 丟丝万丏丟丑丈丗业) { }

}
