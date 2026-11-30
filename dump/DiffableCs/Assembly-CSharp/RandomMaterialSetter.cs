//Type is in global namespace

public class RandomMaterialSetter : MonoBehaviour
{
	[SerializeField]
	private Renderer usedRenderer; //Field offset: 0x20
	[SerializeField]
	private Material[] materialsToSet; //Field offset: 0x28

	public RandomMaterialSetter() { }

	public void Execute() { }

}
