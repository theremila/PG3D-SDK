//Type is in global namespace

public class LogsCollector : MonoBehaviour
{
	private List<LogsCollectorLog> 丒丗一不丑丕丌丅东; //Field offset: 0x20
	private bool 丒万丆一丒丞丟专丌; //Field offset: 0x28
	public Action<LogsCollectorLog> OnLogDetected; //Field offset: 0x30
	private bool 与丁业丈丑七万下丏; //Field offset: 0x38
	private bool 丗万丅丆丅丐丏七一; //Field offset: 0x39
	[SerializeField]
	private LogType[] logTypes; //Field offset: 0x40
	private bool 丗丁丟丈丘丏丂丌丅; //Field offset: 0x48

	public List<LogsCollectorLog> 上一业业丒丗丅世丑
	{
		 get { } //Length: 5
	}

	public LogsCollector() { }

	private void Awake() { }

	public void ClearLogs() { }

	public void EndLogging() { }

	public List<LogsCollectorLog> get_logs() { }

	public List<LogsCollectorLog> logsOfType(LogType 丐丄丈业丆七丆不丕) { }

	public List<LogsCollectorLog> logsOfTypes(LogType[] 丈一丅世丕不东万丄) { }

	private void OnDestroy() { }

	public void StartLogging(bool 丌上丌与丈世丗且丄 = false) { }

	private void Update() { }

	private void 世专与世专世丕丞丈(string 丅丞丏专丈丘丏丒丌, string 丞丞丌万丞丏丒东丝, LogType 丐丄丈业丆七丆不丕) { }

}
