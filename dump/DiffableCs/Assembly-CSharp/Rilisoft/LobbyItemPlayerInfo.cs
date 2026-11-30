namespace Rilisoft;

public class LobbyItemPlayerInfo : ISerializationCallbackReceiver
{
	private 丁丕三丟业丟七专不 _craftStarted; //Field offset: 0x10
	[SerializeField]
	private long CraftStarted; //Field offset: 0x18
	[SerializeField]
	public string InfoId; //Field offset: 0x20
	[SerializeField]
	public bool IsCrafted; //Field offset: 0x28
	[SerializeField]
	public bool IsCraftedAndNotShown; //Field offset: 0x29
	[SerializeField]
	public bool IsEquiped; //Field offset: 0x2A
	[FormerlySerializedAs("IsNew")]
	[Obsolete("Используй свойтво!!!")]
	[SerializeField]
	private bool _isNew; //Field offset: 0x2B
	[SerializeField]
	public List<LobbyItemPlayerLockerInfo> Lockers; //Field offset: 0x30

	public int CraftStartedTime
	{
		 get { } //Length: 11
		 set { } //Length: 69
	}

	public bool isNew
	{
		 get { } //Length: 5
		 set { } //Length: 115
	}

	public LobbyItemPlayerInfo() { }

	public virtual bool Equals(object 且丄丐丄丒丌东丙万) { }

	public int get_CraftStartedTime() { }

	public bool get_isNew() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public void set_CraftStartedTime(int 丞丟丟上七丗不下丐) { }

	public void set_isNew(bool 丞丟丟上七丗不下丐) { }

	public void 丆业丟丛东丒丂丝丞(LobbyItemPlayerInfo 与七万丘且上丅丘丌) { }

}
