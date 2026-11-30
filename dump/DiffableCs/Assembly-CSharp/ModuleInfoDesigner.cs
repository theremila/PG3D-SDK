//Type is in global namespace

public class ModuleInfoDesigner : MonoBehaviour
{
	[SerializeField]
	public ModuleType Type; //Field offset: 0x20
	[SerializeField]
	public ModuleCategory Category; //Field offset: 0x24
	[SerializeField]
	public int Up; //Field offset: 0x28
	[SerializeField]
	public int CountForUp; //Field offset: 0x2C
	[SerializeField]
	public int Weight; //Field offset: 0x30

	public ModuleInfoDesigner() { }

}
