//Type is in global namespace

public class LogsCollector : MonoBehaviour
{
	private List<LogsCollectorLog> 七丁且专丌一丘下丅; //Field offset: 0x20
	private bool 不丁丞不丑世丁一丕; //Field offset: 0x28
	public Action<LogsCollectorLog> OnLogDetected; //Field offset: 0x30
	private bool 丙丄丟丁世业业丂一; //Field offset: 0x38
	private bool 丏下丒丗丐世专丝万; //Field offset: 0x39
	[SerializeField]
	private LogType[] logTypes; //Field offset: 0x40
	private bool 丏丏丘丏丞业丙一丘; //Field offset: 0x48

	public List<LogsCollectorLog> 丑丆丆不丛丅丞丏丛
	{
		 get { } //Length: 5
	}

	public LogsCollector() { }

	private void Awake() { }

	public void ClearLogs() { }

	public void EndLogging() { }

	public List<LogsCollectorLog> get_logs() { }

	public List<LogsCollectorLog> logsOfType(LogType 专万丁丌且丌万丟丘) { }

	public List<LogsCollectorLog> logsOfTypes(LogType[] 与丟丒一且丙下专丐) { }

	private void OnDestroy() { }

	public void StartLogging(bool 丏专七丐丌万丏丟丝 = false) { }

	private void Update() { }

	private void 丐专丏专丟丕丒丏丑(string 丕丏东丁世万丆专与, string 且丐丌世丙丘业丆丈, LogType 专万丁丌且丌万丟丘) { }

}
