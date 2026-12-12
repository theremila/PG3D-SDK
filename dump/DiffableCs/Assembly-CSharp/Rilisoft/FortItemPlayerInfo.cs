namespace Rilisoft;

public class FortItemPlayerInfo
{
	[SerializeField]
	public long CraftStarted; //Field offset: 0x10
	[SerializeField]
	public long EquipTime; //Field offset: 0x18
	[SerializeField]
	public string InfoId; //Field offset: 0x20
	[SerializeField]
	public bool IsCrafted; //Field offset: 0x28
	[SerializeField]
	public bool IsCraftedAndNotShown; //Field offset: 0x29
	[SerializeField]
	public bool IsEquiped; //Field offset: 0x2A
	[SerializeField]
	public bool IsNew; //Field offset: 0x2B
	[SerializeField]
	public List<FortItemPlayerLockerInfo> Lockers; //Field offset: 0x30

	public FortItemPlayerInfo() { }

	public virtual bool Equals(object 丕世上丌丆丌丑丆且) { }

	public void 丅丅丏丅丆丁下丁一(FortItemPlayerInfo 丕万世丒专丄业不丝) { }

}
