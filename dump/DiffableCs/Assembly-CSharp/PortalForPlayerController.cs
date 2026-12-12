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
	private Transform 丟上丌与丅不世七丁; //Field offset: 0x40

	public PortalForPlayerController() { }

	private void OnTriggerEnter(Collider 丙丁不下下丅东丄三) { }

	private void OnTriggerExit(Collider 丙丁不下下丅东丄三) { }

	private void Start() { }

	public void Teleport() { }

}
