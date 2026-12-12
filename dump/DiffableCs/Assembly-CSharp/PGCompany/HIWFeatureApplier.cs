namespace PGCompany;

public class HIWFeatureApplier : MonoBehaviour
{
	[Header("Background")]
	public UISprite bg; //Field offset: 0x20
	public UITexture bgGrad; //Field offset: 0x28
	public UITexture pattern; //Field offset: 0x30
	public UITexture rays1; //Field offset: 0x38
	public UITexture rays2; //Field offset: 0x40
	public UITexture rays3; //Field offset: 0x48
	public UITexture rays4; //Field offset: 0x50
	[Header("Content")]
	public UILabel header; //Field offset: 0x58
	public UILabel header2; //Field offset: 0x60
	public UILabel header3; //Field offset: 0x68
	public UITextureMasked img1; //Field offset: 0x70
	public UILabel text1; //Field offset: 0x78
	public UITextureMasked img2; //Field offset: 0x80
	public UILabel text2; //Field offset: 0x88
	public UITextureMasked img3; //Field offset: 0x90
	public UILabel text3; //Field offset: 0x98
	public UITextureMasked img4; //Field offset: 0xA0
	public UILabel text4; //Field offset: 0xA8
	public UILabel description; //Field offset: 0xB0
	[Header("Rule containers (shown/hidden by content)")]
	public GameObject rule1; //Field offset: 0xB8
	public GameObject rule2; //Field offset: 0xC0
	public GameObject rule3; //Field offset: 0xC8
	public GameObject rule4; //Field offset: 0xD0
	[Header("Rule fx holders (preset ruleFx is spawned here)")]
	public Transform fx1; //Field offset: 0xD8
	public Transform fx2; //Field offset: 0xE0
	public Transform fx3; //Field offset: 0xE8
	public Transform fx4; //Field offset: 0xF0
	[Header("Arrows between rules")]
	public GameObject arrow1; //Field offset: 0xF8
	public GameObject arrow2; //Field offset: 0x100
	public GameObject arrow3; //Field offset: 0x108
	[Header("Layout")]
	public UITable rulesTable; //Field offset: 0x110
	[Header("Feature")]
	public HIWFeatureSettings settings; //Field offset: 0x118

	public HIWFeatureApplier() { }

	public void Apply(HIWFeatureSettings 且丗丑丁万不不丐上) { }

	public void ApplyRules(HIWFeatureSettings 且丗丑丁万不不丐上) { }

	private void OnEnable() { }

	private static void 一丄丈且丐东不丅专(GameObject 丂丄丝丂业一丝丆丟, bool 一丕丝且丌业丕不业) { }

	private static void 一丑丞丟丁丕万丘上(Transform 丁下丄丄世七丁丅丐, GameObject 专丌丐丝丏丒丂专丂, bool 丌一丄丅与丁丂丝丏) { }

	[CompilerGenerated]
	private void 丌业丐丏丏万专万丘() { }

	private static void 与下上丐丁上七不三(UILabel 丏丂与下一丏上丑丒, string 丁丑上丌下专丈一丆) { }

	private void 东三丕万一丛丆一丐() { }

	private static void 丝万丂丁丐一东丛三(UITextureMasked 不丁丌专丅专丗丌丌, UILabel 丏丂与下一丏上丑丒, GameObject 丌丝丗三与丕丈丐丄, Item 万丙且丕丑丛丕下下, bool 丌一丄丅与丁丂丝丏) { }

}
