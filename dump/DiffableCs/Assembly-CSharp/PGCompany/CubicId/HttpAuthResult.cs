namespace PGCompany.CubicId;

internal struct HttpAuthResult
{
	[JsonProperty("server_time")]
	public long serverTime; //Field offset: 0x0
	[JsonProperty("player_id")]
	public string playerId; //Field offset: 0x8
	[JsonProperty("hash")]
	public string hash; //Field offset: 0x10
	[JsonProperty("create_to")]
	public int createTo; //Field offset: 0x18
	[JsonProperty("check_version")]
	public JObject checkVersion; //Field offset: 0x20
	[JsonProperty("queue_place")]
	public int queuePlace; //Field offset: 0x28
	[JsonProperty("polling_timeout")]
	public long pollingTimeout; //Field offset: 0x30
	[JsonProperty("err_code")]
	public int errCode; //Field offset: 0x38
	[JsonProperty("currency")]
	public string currency; //Field offset: 0x40
	[JsonProperty("reason_key")]
	public string reasonKey; //Field offset: 0x48
	[JsonProperty("end_time")]
	public long endTime; //Field offset: 0x50
	[JsonProperty("url")]
	public string url; //Field offset: 0x58
	[JsonProperty("token")]
	public string token; //Field offset: 0x60
	[JsonProperty("status")]
	public string status; //Field offset: 0x68
	[JsonProperty("namespace")]
	public string namespaceName; //Field offset: 0x70
	[JsonProperty("req_id")]
	public int reqId; //Field offset: 0x78

	internal Dictionary<String, Object> 下下一三丘丐且丘下() { }

}
