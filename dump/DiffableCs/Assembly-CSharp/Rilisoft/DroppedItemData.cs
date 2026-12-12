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
	public 丙七丞七丈上丗世专 DropCategory; //Field offset: 0x30
	[JsonProperty("g")]
	[SerializeField]
	public bool IsGuaranteed; //Field offset: 0x34

	public DroppedItemData() { }

	public virtual string ToString() { }

	[CompilerGenerated]
	private bool 七丝下丕专丞且世丞(GameEventItemContainer 不丆上东丆东丘丆丒) { }

	[CompilerGenerated]
	private bool 万丒七丐丐丄丞三东(丙丁丁丗丌丗丁丘丝 不丆上东丆东丘丆丒) { }

	public void 丈不万丟东专丟业丒(GameEventItemData 下三一丞丐且下丁丝, 丙丁丁丗丌丗丁丘丝 丑且丁世丙下七丏丝, GameEventItemContainer 丌丝丗三与丕丈丐丄, 丝丒七不丟丄丕下丄 丆丞丝丙丗丆丐丕丟, bool 丟丈丞世且一下上丘) { }

	[CompilerGenerated]
	private bool 上三专丐丛与丈与世(GameEventItem 丐丅丙丗与业丌上丅) { }

	public GameEventItem 下下三丂丕一丒三业() { }

	public 丝丒七不丟丄丕下丄 与丈上丅丗丑上且丙() { }

	public GameEventItemContainer 丒专丙丁丒业丝专丘() { }

	[CompilerGenerated]
	private bool 专丂一上丏一丙不专(GameEventItem 丐丅丙丗与业丌上丅) { }

}
