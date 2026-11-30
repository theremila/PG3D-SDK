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

	public void Apply(HIWFeatureSettings 丆专丆七丛丁丆万丂) { }

	public void ApplyRules(HIWFeatureSettings 丆专丆七丛丁丆万丂) { }

	private void OnEnable() { }

	private static void 万丘丌丟不丛丛丑丂(GameObject 上且不丌万丒丛一丆, bool 下丛万丄丈一丗丘丕) { }

	private static void 丏且丝万丞业丗丘丁(UITextureMasked 不丏与丞丂丄丞东丄, UILabel 下丈丒世丐上且丄丙, GameObject 丙七丕丂丘丈丕丆丟, Item 世丅丐丆丘业丂丒丂, bool 万万丏丂业丒东丝丛) { }

	private static void 丐丟专丏上世丏丄且(Transform 丐丑丝丁三丕不上丕, GameObject 不丑丛丌丅丆一丅下, bool 万万丏丂业丒东丝丛) { }

	private void 丛丂世丄丌丙七丁丝() { }

	private static void 东丆业万丅与专不丕(UILabel 下丈丒世丐上且丄丙, string 丞丝丒万丄上丒丅丑) { }

	[CompilerGenerated]
	private void 丟世丗丟丞丝丑丗丆() { }

}
