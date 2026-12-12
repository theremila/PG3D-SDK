//Type is in global namespace

internal sealed class CopyActiveSelfState : PGBehaviour
{
	public List<GameObject> copyStateTo; //Field offset: 0x50
	public List<GameObject> CopyInvertStateTo; //Field offset: 0x58
	public List<GameObject> copyHierarchyStateTo; //Field offset: 0x60
	public List<GameObject> CopyHierarchyInvertStateTo; //Field offset: 0x68
	[Space(15)]
	public List<Behaviour> CopyStateToComponent; //Field offset: 0x70
	public List<Behaviour> CopyInvertStateToComponent; //Field offset: 0x78
	public List<Behaviour> CopyHierarchyStateToComponent; //Field offset: 0x80
	public List<Behaviour> CopyHierarchyInvertStateToComponent; //Field offset: 0x88

	public CopyActiveSelfState() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	private void 一不丁丗丞丗丁丘不(Behaviour 丛丟丆丅丆丞丟丗丁) { }

	private void 丆丁丙下万丛且丟一() { }

	[CompilerGenerated]
	private void 丗上七业丅丗与下丝(Behaviour 丛丟丆丅丆丞丟丗丁) { }

	[CompilerGenerated]
	private void 且下丑丑丂七七东丒(Behaviour 丛丟丆丅丆丞丟丗丁) { }

	[CompilerGenerated]
	private void 丝万丆不且丟丒业丈(Behaviour 丛丟丆丅丆丞丟丗丁) { }

}
