//Type is in global namespace

internal sealed class PlatformDependentActive : PGBehaviour
{
	[SerializeField]
	private bool showOnAndroid; //Field offset: 0x50
	[SerializeField]
	private bool showOnIos; //Field offset: 0x51
	[SerializeField]
	private bool showOnStandalone; //Field offset: 0x52
	[SerializeField]
	private bool showOnMACOSOverride; //Field offset: 0x53
	[SerializeField]
	private bool showOnMACOS; //Field offset: 0x54
	[SerializeField]
	private bool useForComponentOnly; //Field offset: 0x55
	[SerializeField]
	private MonoBehaviour component; //Field offset: 0x58

	public PlatformDependentActive() { }

	public void Awake() { }

}
