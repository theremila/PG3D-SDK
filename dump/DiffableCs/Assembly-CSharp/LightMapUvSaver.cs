//Type is in global namespace

public class LightMapUvSaver : MonoBehaviour
{
	internal class MeshRenderWithName
	{
		public int lmIndex; //Field offset: 0x10
		public string name; //Field offset: 0x18
		public string parentName; //Field offset: 0x20
		public int siblingIndex; //Field offset: 0x28
		public Vector4 uvTiling; //Field offset: 0x2C

		public MeshRenderWithName() { }

	}

	public List<MeshRenderWithName> meshRenderersToSave; //Field offset: 0x20
	private List<MeshRenderer> 丏七丞丐丆东丒丝丘; //Field offset: 0x28
	public Texture2D[] oldLightmaps; //Field offset: 0x30

	public LightMapUvSaver() { }

	private void 七不丟丗丗丛业丐丅() { }

	private void 世丝业与三丏丘上丂() { }

	private MeshRenderer 东丁专三丏丐丅丂丝(string 丐下丄丆丏世丁一一, int 不东七丝丝且丟业丘, string 七丛丝丅且丝七丅丁) { }

}
