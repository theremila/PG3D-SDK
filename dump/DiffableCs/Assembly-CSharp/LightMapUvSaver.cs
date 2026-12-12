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
	private List<MeshRenderer> 丄丕丙丝一与丒东一; //Field offset: 0x28
	public Texture2D[] oldLightmaps; //Field offset: 0x30

	public LightMapUvSaver() { }

	private void 上丛丛丞丈丞且丆一() { }

	private MeshRenderer 丏丕丈不丞不丝丙丒(string 丞七专万丞丐一三丒, int 丒丟下下一一丙不上, string 且业丒丐丈不丌三丄) { }

	private void 且丛丌丛丁丏丆丈丗() { }

}
