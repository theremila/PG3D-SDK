//Type is in global namespace

internal class SwitchStateOnDisableAndDestroy : PGBehaviour
{
	[SerializeField]
	private List<GameObject> _objectsToActivateOnDisable; //Field offset: 0x50
	[SerializeField]
	private List<GameObject> _objectsToDeactivateOnDisable; //Field offset: 0x58
	[SerializeField]
	private List<Behaviour> _componentsToActivateOnDisable; //Field offset: 0x60
	[SerializeField]
	private List<Behaviour> _componentsToDeactivateOnDisable; //Field offset: 0x68
	[SerializeField]
	[Space(10)]
	private List<GameObject> _objectsToActivateOnDestroy; //Field offset: 0x70
	[SerializeField]
	private List<GameObject> _objectsToDeactivateOnDestroy; //Field offset: 0x78
	[SerializeField]
	private List<Behaviour> _componentsToActivateOnDestroy; //Field offset: 0x80
	[SerializeField]
	private List<Behaviour> _componentsToDeactivateOnDestroy; //Field offset: 0x88

	public SwitchStateOnDisableAndDestroy() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void 与丐丆丙丙丁东三丛(List<Behaviour> 丑上丈专七丝丑丆丗, bool 丒丕三丗七且丑丄且) { }

	private void 丒丒不万丌东丞丅丕(List<GameObject> 丟丗且三丘丏业丂丞, bool 丒丕三丗七且丑丄且) { }

}
