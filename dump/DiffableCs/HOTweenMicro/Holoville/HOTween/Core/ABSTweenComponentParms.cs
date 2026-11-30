namespace Holoville.HOTween.Core;

public abstract class ABSTweenComponentParms
{
	protected string id; //Field offset: 0x10
	protected int intId; //Field offset: 0x18
	protected bool autoKillOnComplete; //Field offset: 0x1C
	protected UpdateType updateType; //Field offset: 0x20
	protected float timeScale; //Field offset: 0x24
	protected int loops; //Field offset: 0x28
	protected LoopType loopType; //Field offset: 0x2C
	protected bool isPaused; //Field offset: 0x30
	protected TweenCallback onStart; //Field offset: 0x38
	protected TweenCallbackWParms onStartWParms; //Field offset: 0x40
	protected Object[] onStartParms; //Field offset: 0x48
	protected TweenCallback onUpdate; //Field offset: 0x50
	protected TweenCallbackWParms onUpdateWParms; //Field offset: 0x58
	protected Object[] onUpdateParms; //Field offset: 0x60
	protected TweenCallback onPluginUpdated; //Field offset: 0x68
	protected TweenCallbackWParms onPluginUpdatedWParms; //Field offset: 0x70
	protected Object[] onPluginUpdatedParms; //Field offset: 0x78
	protected TweenCallback onPause; //Field offset: 0x80
	protected TweenCallbackWParms onPauseWParms; //Field offset: 0x88
	protected Object[] onPauseParms; //Field offset: 0x90
	protected TweenCallback onPlay; //Field offset: 0x98
	protected TweenCallbackWParms onPlayWParms; //Field offset: 0xA0
	protected Object[] onPlayParms; //Field offset: 0xA8
	protected TweenCallback onRewinded; //Field offset: 0xB0
	protected TweenCallbackWParms onRewindedWParms; //Field offset: 0xB8
	protected Object[] onRewindedParms; //Field offset: 0xC0
	protected TweenCallback onStepComplete; //Field offset: 0xC8
	protected TweenCallbackWParms onStepCompleteWParms; //Field offset: 0xD0
	protected Object[] onStepCompleteParms; //Field offset: 0xD8
	protected TweenCallback onComplete; //Field offset: 0xE0
	protected TweenCallbackWParms onCompleteWParms; //Field offset: 0xE8
	protected Object[] onCompleteParms; //Field offset: 0xF0
	protected bool manageBehaviours; //Field offset: 0xF8
	protected bool manageGameObjects; //Field offset: 0xF9
	protected Behaviour[] managedBehavioursOn; //Field offset: 0x100
	protected Behaviour[] managedBehavioursOff; //Field offset: 0x108
	protected GameObject[] managedGameObjectsOn; //Field offset: 0x110
	protected GameObject[] managedGameObjectsOff; //Field offset: 0x118

	protected ABSTweenComponentParms() { }

	protected void InitializeOwner(ABSTweenComponent p_owner) { }

}
