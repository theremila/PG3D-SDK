namespace Rilisoft;

public class DroppedItemData
{
	[SerializeField]
	public int ChestId; //Field offset: 0x10
	[SerializeField]
	public int ContainerId; //Field offset: 0x14
	[SerializeField]
	public string EventId; //Field offset: 0x18
	[SerializeField]
	public bool IsFreeSpin; //Field offset: 0x20
	[SerializeField]
	public GameEventItemData ItemData; //Field offset: 0x28
	[SerializeField]
	public 万东丞丆丕丙且丞丟 DropCategory; //Field offset: 0x30
	[JsonProperty("g")]
	[SerializeField]
	public bool IsGuaranteed; //Field offset: 0x34

	public DroppedItemData() { }

	public virtual string ToString() { }

	[CompilerGenerated]
	private bool 一一丄丁丙丁丂上丁(GameEventItem 丟丑东不丟万丒三下) { }

	[CompilerGenerated]
	private bool 丄世丝丈上丘丈专且(GameEventItemContainer 且丗丌东丕东丏三丙) { }

	public GameEventItem 不一丙一与丟丒丟丕() { }

	public void 不丆与丅丟丑七下丝(GameEventItemData 丒业丙丙丁丑丁不丝, 上上世丏丟丁丝一三 丏丆一丌专丁丙东丞, GameEventItemContainer 丙七丕丂丘丈丕丆丟, 丘丌丑专七专七世丈 丘下丘丘一上丌且丕, bool 丐与丈丑与丒丆丗世) { }

	[CompilerGenerated]
	private bool 丑丌丞丂丐东丆丘丐(上上世丏丟丁丝一三 且丗丌东丕东丏三丙) { }

	[CompilerGenerated]
	private bool 丕丁丅丛丞丌丅丈且(GameEventItem 丟丑东不丟万丒三下) { }

	public 丘丌丑专七专七世丈 丛业丈世业丕东丆丈() { }

	public GameEventItemContainer 丞丈丑且丒三丐专丄() { }

}
