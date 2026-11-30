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

	private void 丂丒丛且不丘世丕丛(List<GameObject> 与丌丗丁丈一丝丝不, bool 丗丁丈丒丕三丗东丅) { }

	private void 业万丘丟一下丂丞万(List<Behaviour> 丈丌丟丙丈七丈七丏, bool 丗丁丈丒丕三丗东丅) { }

}
