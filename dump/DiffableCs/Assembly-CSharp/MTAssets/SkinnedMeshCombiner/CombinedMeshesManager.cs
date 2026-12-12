namespace MTAssets.SkinnedMeshCombiner;

[AddComponentMenu(null)]
[ExecuteInEditMode]
public class CombinedMeshesManager : MonoBehaviour
{
	internal enum 丆丒丅丄且丁与不专 : int
	{
		OneMeshPerMaterial = 0,
		AllInOne = 1,
		JustMaterialColors = 2,
		OnlyAnima2dMeshes = 3,
	}

	[HideInInspector]
	public GameObject rootGameObject; //Field offset: 0x20
	[HideInInspector]
	public 丆丒丅丄且丁与不专 mergeMethodUsed; //Field offset: 0x28
	[HideInInspector]
	public GameObject resultOfConversionToStaticMesh; //Field offset: 0x30
	[HideInInspector]
	public SkinnedMeshRenderer[] sourceMeshes; //Field offset: 0x38

	public CombinedMeshesManager() { }

}
