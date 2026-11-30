namespace PGCompany;

public class PresentationSkip : PGBehaviour
{
	public GameObject _skipLabel; //Field offset: 0x50
	[FormerlySerializedAs("_presentationView")]
	public PresentationView presentationView; //Field offset: 0x58

	public PresentationSkip() { }

	private void OnEnable() { }

	public void U_ShowButton() { }

	public void U_SkipButton() { }

}
