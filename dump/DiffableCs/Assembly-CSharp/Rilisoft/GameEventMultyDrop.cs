namespace Rilisoft;

public class GameEventMultyDrop : MonoBehaviour
{
	public float autoHideTime; //Field offset: 0x20
	public UIWidget[] dropWidgets; //Field offset: 0x28
	public UIBasicSprite[] dropTextures; //Field offset: 0x30
	public UIBasicSprite[] dropBackgrounds; //Field offset: 0x38
	public UILabel[] labels; //Field offset: 0x40
	public UILabel[] countLabels; //Field offset: 0x48
	public Transform[] drops; //Field offset: 0x50
	public Transform[] slots; //Field offset: 0x58
	private Single[] 丛丟丙丗七七丑三丏; //Field offset: 0x60
	private Single[] 万东七丏专且七丆业; //Field offset: 0x68
	public bool _Test; //Field offset: 0x70
	public AnimationCurve curva; //Field offset: 0x78
	public UIWidget[][] widgets; //Field offset: 0x80
	private bool 丆东一丑丄丕三丐丌; //Field offset: 0x88

	public GameEventMultyDrop() { }

	private void Awake() { }

	private void OnDisable() { }

	public void Show(GameEventItemData 万丙且丕丑丛丕下下) { }

	public void Show(ClanItem 万丙且丕丑丛丕下下) { }

	private void Update() { }

	private void 下不丈丟万世丅世丌() { }

	private UIBasicSprite 丌丕丅丄且丙下且一(int 三丄丛丛丌丂三丂丏) { }

	private void 丐丗丁上丆丞丅丁丄(Transform 丂丑丕专丐丄丟上丙, ref float 下万东丛丌丐七上丆, int 三丄丛丛丌丂三丂丏) { }

	private void 丑丛与业且丘丘丞丆(UIWidget 三丏丌丑业丐丛丗丈, ref float 丏一丒上丛丝丏三丌, int 三丄丛丛丌丂三丂丏) { }

	private void 业丈丌丒七世七丛丁(int 三丄丛丛丌丂三丂丏) { }

	private UIBasicSprite 丞万丆丄丗世七上丈(int 三丄丛丛丌丂三丂丏) { }

}
