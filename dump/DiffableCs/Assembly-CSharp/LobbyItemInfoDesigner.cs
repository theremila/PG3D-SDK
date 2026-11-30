//Type is in global namespace

public class LobbyItemInfoDesigner : MonoBehaviour
{
	public string BindedEventName; //Field offset: 0x20
	public LobbyItemBuff[] Buffs; //Field offset: 0x28
	public string EffectLocKey; //Field offset: 0x30
	public bool IsHidedItem; //Field offset: 0x38
	public string Lkey; //Field offset: 0x40
	public LobbyItemLockInfo[] Lockers; //Field offset: 0x48
	public Material[] materials; //Field offset: 0x50
	public LobbyItemSlot slot; //Field offset: 0x58

	public LobbyItemInfoDesigner() { }

}
