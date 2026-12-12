//Type is in global namespace

public class RoyaleAvatar : MonoBehaviour
{
	public static readonly string ARM_LEFT_BONE_NAME; //Field offset: 0x0
	public static readonly string ARM_RIGHT_BONE_NAME; //Field offset: 0x8
	private static readonly string 丙丌丁丏世丑东上且; //Field offset: 0x10
	private static readonly string 上一丈七丆一丌三业; //Field offset: 0x18
	private static readonly string 丕且且丈一丙不上丅; //Field offset: 0x20
	private static readonly string 丅下上丝七三丁一丆; //Field offset: 0x28
	private static Dictionary<String, Transform> 下丆丒丞世与丗且万; //Field offset: 0x30
	public SkinnedMeshRenderer armsMeshRenderer; //Field offset: 0x20
	public SkinnedMeshRenderer bodyMeshRenderer; //Field offset: 0x28
	public SkinnedMeshRenderer headMeshRenderer; //Field offset: 0x30
	public SkinnedMeshRenderer legsMeshRenderer; //Field offset: 0x38
	public bool EnableBackElementsWhenArmorIsOn; //Field offset: 0x40
	public GameObject[] backElements; //Field offset: 0x48
	public Texture skinTexture; //Field offset: 0x50
	public Material lowMaterial; //Field offset: 0x58
	public Renderer[] AdditionalInvisRenderers; //Field offset: 0x60
	[HideInInspector]
	public Material[] AdditionalInvisMaterials; //Field offset: 0x68
	public EffectBones[] effects; //Field offset: 0x70
	public EffectBones effectsForMutationMode; //Field offset: 0x78
	public bool useLowBodyByWeapon; //Field offset: 0x90
	public bool useEffectsOnLowDevices; //Field offset: 0x91
	public bool useEffectsOnFirstPerson; //Field offset: 0x92
	public bool NotUseLegsAndBoots; //Field offset: 0x93
	public bool UseDjinnTrailPoint; //Field offset: 0x94

	private static RoyaleAvatar() { }

	public RoyaleAvatar() { }

	internal static void 丂业万丄丄丆三专万(GameObject 上下丕三丁丒丗丛丑, SkinnedMeshRenderer 七丆丌丞万丙丅万丏) { }

	internal static void 丆丙丐上丏七且丛丘(SkinnedMeshRenderer 丈下上与三丕下世下, SkinnedMeshRenderer 上丈丅一丘丙且与丙, Transform[] 万丘世丌丒万世下与 = null) { }

	internal static bool 三丟丘丛丌七三三三(string 丐丆丏丏丐东万丂丐, bool 专丆丘且万丕七三丁) { }

	internal static string 下世丁丄丐七且不丟(string 丌丞下丐一丂不世丗, bool 专丆丘且万丕七三丁 = false) { }

	internal static bool 东丁丏丅丘世丕世万(string 丐丆丏丏丐东万丂丐, bool 专丆丘且万丕七三丁) { }

}
