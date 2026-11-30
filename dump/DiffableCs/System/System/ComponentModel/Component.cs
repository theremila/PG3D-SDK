namespace System.ComponentModel;

[ClassInterface(ClassInterfaceType::AutoDispatch (1))]
[ComVisible(True)]
[DesignerCategory("Component")]
public class Component : MarshalByRefObject, IComponent, IDisposable
{
	private static readonly object EventDisposed; //Field offset: 0x0
	private ISite site; //Field offset: 0x18
	private EventHandlerList events; //Field offset: 0x20

	[Browsable(False)]
	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public override event EventHandler Disposed
	{
		 add { } //Length: 213
		 remove { } //Length: 213
	}

	protected override bool CanRaiseEvents
	{
		 get { } //Length: 3
	}

	internal bool CanRaiseEventsInternal
	{
		internal get { } //Length: 20
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public IContainer Container
	{
		 get { } //Length: 76
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	protected bool DesignMode
	{
		 get { } //Length: 76
	}

	protected EventHandlerList Events
	{
		 get { } //Length: 109
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public override ISite Site
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	private static Component() { }

	public Component() { }

	public override void add_Disposed(EventHandler value) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	protected override bool get_CanRaiseEvents() { }

	internal bool get_CanRaiseEventsInternal() { }

	public IContainer get_Container() { }

	protected bool get_DesignMode() { }

	protected EventHandlerList get_Events() { }

	public override ISite get_Site() { }

	protected override object GetService(Type service) { }

	public override void remove_Disposed(EventHandler value) { }

	public override void set_Site(ISite value) { }

	public virtual string ToString() { }

}
