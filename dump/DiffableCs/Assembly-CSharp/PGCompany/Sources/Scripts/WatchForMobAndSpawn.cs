namespace PGCompany.Sources.Scripts;

internal sealed class WatchForMobAndSpawn : MonoBehaviour
{
	[SerializeField]
	private float timeSpawnMobSec; //Field offset: 0x20
	[SerializeField]
	private bool spawnOnEnable; //Field offset: 0x24
	[Header("ID желаемого моба (должен быть указан в CampaignSettings)")]
	[SerializeField]
	private string _preferredMobId; //Field offset: 0x28
	private float 下丌丐万不丟丛上丆; //Field offset: 0x30
	private GameObject 丑丞丂丈与专东不业; //Field offset: 0x38

	public WatchForMobAndSpawn() { }

	private void OnDestroy() { }

	private void OnEnable() { }

	private void Start() { }

	private void Update() { }

	private void 丄七七七丐下丗不下() { }

	[CompilerGenerated]
	private bool 丏下丁丁丈丆丂丝三(string 丈丞丗丞丞丂世丆丒) { }

	private void 丘丆丙丘丄丄丝且丄() { }

	private void 丙丒丑世丙不世三丙() { }

}
