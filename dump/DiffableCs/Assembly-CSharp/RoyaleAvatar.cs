//Type is in global namespace

public class RoyaleAvatar : MonoBehaviour
{
	public static readonly string ARM_LEFT_BONE_NAME; //Field offset: 0x0
	public static readonly string ARM_RIGHT_BONE_NAME; //Field offset: 0x8
	private static readonly string 丆丑丗丛丏丑丟东业; //Field offset: 0x10
	private static readonly string 丟与东七丄万丞与丕; //Field offset: 0x18
	private static readonly string 七丟上丆业丗丏业且; //Field offset: 0x20
	private static readonly string 世丌丝丑丅丑与丘丐; //Field offset: 0x28
	private static Dictionary<String, Transform> 丁上丗丝不三丏丝丄; //Field offset: 0x30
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

	internal static void 七丙七丁丞丐丏下丐(SkinnedMeshRenderer 下丙丆丆丑业专三丞, SkinnedMeshRenderer 业一丄丕业与丆丏丝, Transform[] 不丆丆丏业丙三丂一 = null) { }

	internal static void 丆万丅丘世且丒丏丅(GameObject 丐丒丝丙丕丑丝丁丈, SkinnedMeshRenderer 丑东丒丕丆丝三丑丝) { }

	internal static string 上丑七东不专丙东丂(string 丕丌七丘丏丕不丄丒, bool 业丐丂丁与万世东丂 = false) { }

	internal static bool 丘丄且三与丞丌万丑(string 丅上丄七丁七丟不七, bool 业丐丂丁与万世东丂) { }

	internal static bool 东不丝专三与丕业丘(string 丅上丄七丁七丟不七, bool 业丐丂丁与万世东丂) { }

}
