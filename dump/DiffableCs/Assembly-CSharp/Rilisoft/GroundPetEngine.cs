namespace Rilisoft;

internal class GroundPetEngine : PetEngine
{
	private class PetMoveToOwnerState : 丆三丈一丅专与丗且<下丒世丂丒丁丌不下, 下丒世丂丒丁丌不下>
	{
		private GroundPetEngine ctx; //Field offset: 0x20

		internal PetMoveToOwnerState(PetEngine context) { }

		public virtual void Out(下丒世丂丒丁丌不下 toState) { }

		public virtual void Update() { }

	}

	private class PetMoveToTargetState : 丆三丈一丅专与丗且<下丒世丂丒丁丌不下, 下丒世丂丒丁丌不下>
	{
		private GroundPetEngine ctx; //Field offset: 0x20

		internal PetMoveToTargetState(PetEngine context) { }

		public virtual void In(下丒世丂丒丁丌不下 fromState) { }

		public virtual void Out(下丒世丂丒丁丌不下 toState) { }

		public virtual void Update() { }

	}

	[丐丂丅东东丂丂丄丆]
	private NavMeshAgent Nma; //Field offset: 0x238
	public NavMeshPath Path; //Field offset: 0x240

	internal virtual bool CanMoveToPlayer
	{
		internal get { } //Length: 820
	}

	private bool CanTeleportToTarget
	{
		private get { } //Length: 1191
	}

	internal virtual Vector3 MovePosition
	{
		internal get { } //Length: 198
	}

	protected virtual 丆三丈一丅专与丗且<下丒世丂丒丁丌不下, 下丒世丂丒丁丌不下> MoveToOwnerState
	{
		 get { } //Length: 277
	}

	protected virtual 丆三丈一丅专与丗且<下丒世丂丒丁丌不下, 下丒世丂丒丁丌不下> MoveToTargetState
	{
		 get { } //Length: 277
	}

	public GroundPetEngine() { }

	protected virtual void Awake() { }

	internal virtual bool get_CanMoveToPlayer() { }

	private bool get_CanTeleportToTarget() { }

	internal virtual Vector3 get_MovePosition() { }

	protected virtual 丆三丈一丅专与丗且<下丒世丂丒丁丌不下, 下丒世丂丒丁丌不下> get_MoveToOwnerState() { }

	protected virtual 丆三丈一丅专与丗且<下丒世丂丒丁丌不下, 下丒世丂丒丁丌不下> get_MoveToTargetState() { }

	public virtual void StopEngine() { }

	protected virtual void WarpToOwner() { }

}
