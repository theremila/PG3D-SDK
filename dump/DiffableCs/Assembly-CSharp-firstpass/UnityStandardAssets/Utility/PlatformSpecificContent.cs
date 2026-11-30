namespace UnityStandardAssets.Utility;

public class PlatformSpecificContent : MonoBehaviour
{
	private enum BuildTargetGroup : int
	{
		Standalone = 0,
		Mobile = 1,
	}

	[SerializeField]
	private BuildTargetGroup m_BuildTargetGroup; //Field offset: 0x20
	[SerializeField]
	private GameObject[] m_Content; //Field offset: 0x28
	[SerializeField]
	private MonoBehaviour[] m_MonoBehaviours; //Field offset: 0x30
	[SerializeField]
	private bool m_ChildrenOfThisObject; //Field offset: 0x38

	public PlatformSpecificContent() { }

	private void CheckEnableContent() { }

	private void EnableContent(bool enabled) { }

	private void OnEnable() { }

}
