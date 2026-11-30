//Type is in global namespace

public sealed class PortalForPlayerController : MonoBehaviour
{
	public PortalForPlayerController myDublicatePortal; //Field offset: 0x20
	[Header("Выключить автоматичесую телепортацию")]
	public bool teleportByAction; //Field offset: 0x28
	[Header("Выключить стандартный звук телепорта")]
	public bool disableDefaultSound; //Field offset: 0x29
	[Header("Из Assets/Resources/TeleportEffects/")]
	public string teleportEffectName; //Field offset: 0x30
	public float howLongEffectIsEnabled; //Field offset: 0x38
	private Transform 且下丅丙丄丐丟丁丑; //Field offset: 0x40

	public PortalForPlayerController() { }

	private void OnTriggerEnter(Collider 东丙丘丘万七且专丗) { }

	private void OnTriggerExit(Collider 东丙丘丘万七且专丗) { }

	private void Start() { }

	public void Teleport() { }

}
