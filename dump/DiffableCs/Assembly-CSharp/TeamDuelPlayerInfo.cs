//Type is in global namespace

public class TeamDuelPlayerInfo : MonoBehaviour
{
	[SerializeField]
	private Transform _portraitParent; //Field offset: 0x20
	[SerializeField]
	private Transform _frameParent; //Field offset: 0x28
	public MeshRenderer playerMdl; //Field offset: 0x30
	public UILabel nickname; //Field offset: 0x38
	public UILabel rating; //Field offset: 0x40
	public UISprite lvlSprite; //Field offset: 0x48
	[HideInInspector]
	public Material playerMaterial; //Field offset: 0x50
	public GameObject betObject; //Field offset: 0x58
	public GameObject infoObject; //Field offset: 0x60
	public GameObject searchObject; //Field offset: 0x68
	public GameObject loadingInObject; //Field offset: 0x70
	public Transform emojiPoint; //Field offset: 0x78
	[SerializeField]
	internal NetworkStartTable owner; //Field offset: 0x80
	private 丐下丏丘三丙上三三 丆丁丅丕业丄丝丆丛; //Field offset: 0x88

	public TeamDuelPlayerInfo() { }

	public void Clear() { }

	public void FillFromPlayerSettings(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	private void Start() { }

	private void Update() { }

	internal void 丅与丛不丂丛七且不(NetworkStartTable 丅丙丅丑上丂东丑丝) { }

	private void 丈与业万丅丒世丕丈(丐下丏丘三丙上三三 丁万丏丌东丒丝三且) { }

	private void 丈与业万丅丒世丕丈(NetworkStartTable 丅丙丅丑上丂东丑丝) { }

	private void 丑丛世世丟丕万丘下(NetworkStartTable 丅丙丅丑上丂东丑丝) { }

	private void 丑丛世世丟丕万丘下(丐下丏丘三丙上三三 丁万丏丌东丒丝三且) { }

}
