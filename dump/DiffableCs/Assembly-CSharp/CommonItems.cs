//Type is in global namespace

[CreateAssetMenu(fileName = "common_items_data", menuName = "CommonItems", order = 1)]
internal sealed class CommonItems : ScriptableObject
{
	[SerializeField]
	public List<CommonItemCategory> Categories; //Field offset: 0x18

	public CommonItems() { }

}
