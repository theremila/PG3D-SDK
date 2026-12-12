//Type is in global namespace

internal sealed class LootBoxDropInfoView : PGBehaviour
{
	[SerializeField]
	private InventoryItemView chestItemView; //Field offset: 0x50
	[SerializeField]
	private GameObject holder; //Field offset: 0x58
	[SerializeField]
	private GameObject showButton; //Field offset: 0x60
	[SerializeField]
	private List<GameObject> disableOnShow; //Field offset: 0x68
	[SerializeField]
	private DropInfoView dropInfoView; //Field offset: 0x70
	[SerializeField]
	private UILabel header; //Field offset: 0x78
	private 七丌与丂丄丕与丝丟 丝且且丌丂东上丝丒; //Field offset: 0x80
	private 丒丘世世丕丛丌东丏 专一下世丗丘丕七丟; //Field offset: 0x88
	private IDisposable 下丞专一业丙世丝丂; //Field offset: 0x90
	private 业丗丙丝丛丐七丕丌 世丛上丛丙丝丛上丙; //Field offset: 0x98
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"item", "percent"})]
	private List<ValueTuple`2<上丕丂业丈丐七丆上, Decimal>> 丈丗丁丞丅专万丗三; //Field offset: 0xA0
	private string 业丂不丆上丏丐丈业; //Field offset: 0xA8

	public LootBoxDropInfoView() { }

	public void U_Hide() { }

	public void U_Show() { }

	internal void 三业丘东三上一丈丈(List<ValueTuple`2<上丕丂业丈丐七丆上, Decimal>> 丝丒丂丕丞丂丐七丙, string 丂丒万七万七与东丆 = null) { }

	internal void 世丅专与且万丌丗七(七丌与丂丄丕与丝丟 七专世丒丏丈七丈丂, 业丗丙丝丛丐七丕丌 丑且丁世丙下七丏丝 = null) { }

	internal void 世丑丛丐丁七上下东(业丗丙丝丛丐七丕丌 丑且丁世丙下七丏丝, string 丐七三不丛七丛下一) { }

}
