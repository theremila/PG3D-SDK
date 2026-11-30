namespace PGCompany.Analytics;

public sealed class GameLoadingReport
{
	public int TotalMs; //Field offset: 0x10
	public int ConfigMs; //Field offset: 0x14
	public int BundlesMs; //Field offset: 0x18
	public int SceneMs; //Field offset: 0x1C
	public int SwitcherMs; //Field offset: 0x20
	public int AuthMs; //Field offset: 0x24
	public int Attempt; //Field offset: 0x28
	public int ProcessMs; //Field offset: 0x2C
	public int UnityMs; //Field offset: 0x30
	public int FirebaseMs; //Field offset: 0x34
	public int ConfigReadyMs; //Field offset: 0x38
	public int BundlesReadyMs; //Field offset: 0x3C
	public int AuthReadyMs; //Field offset: 0x40
	public int LobbyMs; //Field offset: 0x44
	public int Outcome; //Field offset: 0x48
	public int Network; //Field offset: 0x4C
	public bool FirstLaunch; //Field offset: 0x50
	public string Stage; //Field offset: 0x58
	public string Error; //Field offset: 0x60

	public GameLoadingReport() { }

}
