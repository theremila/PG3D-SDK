//Type is in global namespace

internal class TaskUIImposterRopes : TaskUIImposterModeAbstract
{
	[SerializeField]
	private List<RopeTale> _tales; //Field offset: 0x68
	[SerializeField]
	private List<RopeSocket> _sockets; //Field offset: 0x70
	[SerializeField]
	private List<Color> _possibleColors; //Field offset: 0x78
	[SerializeField]
	private float _minDistanceToSocket; //Field offset: 0x80
	private RopeTale 丕丅丛丆丙丌丘丒三; //Field offset: 0x88
	public AudioClip ropeConnectedClip; //Field offset: 0x90
	public AudioSource audioSource; //Field offset: 0x98

	public TaskUIImposterRopes() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	protected virtual void 一丅世丏丛丆丌丈且() { }

	private void 丆且专丘丟下丒丂万(RopeTale 丁丅不丐丌业不丕丅) { }

	private bool 万丕丙丛丅上丄与专(Vector3 丌丆丆丘丞丁一丘且, out RopeSocket 上丅丆与丅丟丑丆且, out float 丅不七丛丁丒丗丄丅) { }

	protected virtual void 丈丕丆丏丁丈丛丕丈() { }

	private void 丐丂丒三世丄丒与丏(RopeTale 丁丅不丐丌业不丕丅, RopeSocket 一丘且丑丁丌万丂丒) { }

	private bool 丑丙万丈丂丆丐丅丆() { }

	private void 世与丐丗与丈丙专丘(RopeTale 丁丅不丐丌业不丕丅) { }

}
