namespace System.ComponentModel;

[DesignerCategory("Component")]
[TypeConverter(typeof(ComponentConverter))]
public class MarshalByValueComponent : IComponent, IDisposable, IServiceProvider
{
	private static readonly object s_eventDisposed; //Field offset: 0x0
	private ISite _site; //Field offset: 0x10
	private EventHandlerList _events; //Field offset: 0x18

	public override event EventHandler Disposed
	{
		 add { } //Length: 207
		 remove { } //Length: 264
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public override IContainer Container
	{
		 get { } //Length: 76
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public override bool DesignMode
	{
		 get { } //Length: 76
	}

	protected EventHandlerList Events
	{
		 get { } //Length: 106
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public override ISite Site
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	private static MarshalByValueComponent() { }

	public MarshalByValueComponent() { }

	public override void add_Disposed(EventHandler value) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public override IContainer get_Container() { }

	public override bool get_DesignMode() { }

	protected EventHandlerList get_Events() { }

	public override ISite get_Site() { }

	public override object GetService(Type service) { }

	public override void remove_Disposed(EventHandler value) { }

	public override void set_Site(ISite value) { }

	public virtual string ToString() { }

}
