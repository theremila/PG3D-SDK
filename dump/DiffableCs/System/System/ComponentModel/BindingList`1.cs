namespace System.ComponentModel;

public class BindingList : Collection<T>, IBindingList, IList, ICollection, IEnumerable, ICancelAddNew, IRaiseItemChangedEvents
{
	private int addNewPos; //Field offset: 0x0
	private bool raiseListChangedEvents; //Field offset: 0x0
	private bool raiseItemChangedEvents; //Field offset: 0x0
	private PropertyDescriptorCollection _itemTypeProperties; //Field offset: 0x0
	private PropertyChangedEventHandler _propertyChangedEventHandler; //Field offset: 0x0
	private AddingNewEventHandler _onAddingNew; //Field offset: 0x0
	private ListChangedEventHandler _onListChanged; //Field offset: 0x0
	private int _lastChangeIndex; //Field offset: 0x0
	private bool allowNew; //Field offset: 0x0
	private bool allowEdit; //Field offset: 0x0
	private bool allowRemove; //Field offset: 0x0
	private bool userSetAllowNew; //Field offset: 0x0

	public event AddingNewEventHandler AddingNew
	{
		 add { } //Length: 279
		 remove { } //Length: 279
	}

	public override event ListChangedEventHandler ListChanged
	{
		 add { } //Length: 159
		 remove { } //Length: 159
	}

	private bool AddingNewHandled
	{
		private get { } //Length: 63
	}

	public bool AllowEdit
	{
		 get { } //Length: 5
		 set { } //Length: 41
	}

	public bool AllowNew
	{
		 get { } //Length: 44
		 set { } //Length: 109
	}

	public bool AllowRemove
	{
		 get { } //Length: 5
		 set { } //Length: 41
	}

	protected override bool IsSortedCore
	{
		 get { } //Length: 3
	}

	private bool ItemTypeHasDefaultConstructor
	{
		private get { } //Length: 215
	}

	public bool RaiseListChangedEvents
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	protected override ListSortDirection SortDirectionCore
	{
		 get { } //Length: 3
	}

	protected override PropertyDescriptor SortPropertyCore
	{
		 get { } //Length: 3
	}

	protected override bool SupportsChangeNotificationCore
	{
		 get { } //Length: 3
	}

	protected override bool SupportsSearchingCore
	{
		 get { } //Length: 3
	}

	protected override bool SupportsSortingCore
	{
		 get { } //Length: 3
	}

	private override bool System.ComponentModel.IBindingList.AllowEdit
	{
		private get { } //Length: 27
	}

	private override bool System.ComponentModel.IBindingList.AllowNew
	{
		private get { } //Length: 24
	}

	private override bool System.ComponentModel.IBindingList.AllowRemove
	{
		private get { } //Length: 27
	}

	private override bool System.ComponentModel.IBindingList.IsSorted
	{
		private get { } //Length: 20
	}

	private override ListSortDirection System.ComponentModel.IBindingList.SortDirection
	{
		private get { } //Length: 20
	}

	private override PropertyDescriptor System.ComponentModel.IBindingList.SortProperty
	{
		private get { } //Length: 20
	}

	private override bool System.ComponentModel.IBindingList.SupportsChangeNotification
	{
		private get { } //Length: 20
	}

	private override bool System.ComponentModel.IBindingList.SupportsSearching
	{
		private get { } //Length: 20
	}

	private override bool System.ComponentModel.IBindingList.SupportsSorting
	{
		private get { } //Length: 20
	}

	private override bool System.ComponentModel.IRaiseItemChangedEvents.RaisesItemChangedEvents
	{
		private get { } //Length: 5
	}

	public BindingList`1() { }

	public BindingList`1(IList<T> list) { }

	public void add_AddingNew(AddingNewEventHandler value) { }

	public override void add_ListChanged(ListChangedEventHandler value) { }

	public T AddNew() { }

	protected override object AddNewCore() { }

	protected override void ApplySortCore(PropertyDescriptor prop, ListSortDirection direction) { }

	public override void CancelNew(int itemIndex) { }

	private void Child_PropertyChanged(object sender, PropertyChangedEventArgs e) { }

	protected virtual void ClearItems() { }

	public override void EndNew(int itemIndex) { }

	protected override int FindCore(PropertyDescriptor prop, object key) { }

	private object FireAddingNew() { }

	private void FireListChanged(ListChangedType type, int index) { }

	private bool get_AddingNewHandled() { }

	public bool get_AllowEdit() { }

	public bool get_AllowNew() { }

	public bool get_AllowRemove() { }

	protected override bool get_IsSortedCore() { }

	private bool get_ItemTypeHasDefaultConstructor() { }

	public bool get_RaiseListChangedEvents() { }

	protected override ListSortDirection get_SortDirectionCore() { }

	protected override PropertyDescriptor get_SortPropertyCore() { }

	protected override bool get_SupportsChangeNotificationCore() { }

	protected override bool get_SupportsSearchingCore() { }

	protected override bool get_SupportsSortingCore() { }

	private void HookPropertyChanged(T item) { }

	private void Initialize() { }

	protected virtual void InsertItem(int index, T item) { }

	protected override void OnAddingNew(AddingNewEventArgs e) { }

	protected override void OnListChanged(ListChangedEventArgs e) { }

	public void remove_AddingNew(AddingNewEventHandler value) { }

	public override void remove_ListChanged(ListChangedEventHandler value) { }

	protected virtual void RemoveItem(int index) { }

	protected override void RemoveSortCore() { }

	public void ResetBindings() { }

	public void ResetItem(int position) { }

	public void set_AllowEdit(bool value) { }

	public void set_AllowNew(bool value) { }

	public void set_AllowRemove(bool value) { }

	public void set_RaiseListChangedEvents(bool value) { }

	protected virtual void SetItem(int index, T item) { }

	private override void System.ComponentModel.IBindingList.AddIndex(PropertyDescriptor prop) { }

	private override object System.ComponentModel.IBindingList.AddNew() { }

	private override void System.ComponentModel.IBindingList.ApplySort(PropertyDescriptor prop, ListSortDirection direction) { }

	private override int System.ComponentModel.IBindingList.Find(PropertyDescriptor prop, object key) { }

	private override bool System.ComponentModel.IBindingList.get_AllowEdit() { }

	private override bool System.ComponentModel.IBindingList.get_AllowNew() { }

	private override bool System.ComponentModel.IBindingList.get_AllowRemove() { }

	private override bool System.ComponentModel.IBindingList.get_IsSorted() { }

	private override ListSortDirection System.ComponentModel.IBindingList.get_SortDirection() { }

	private override PropertyDescriptor System.ComponentModel.IBindingList.get_SortProperty() { }

	private override bool System.ComponentModel.IBindingList.get_SupportsChangeNotification() { }

	private override bool System.ComponentModel.IBindingList.get_SupportsSearching() { }

	private override bool System.ComponentModel.IBindingList.get_SupportsSorting() { }

	private override void System.ComponentModel.IBindingList.RemoveIndex(PropertyDescriptor prop) { }

	private override void System.ComponentModel.IBindingList.RemoveSort() { }

	private override bool System.ComponentModel.IRaiseItemChangedEvents.get_RaisesItemChangedEvents() { }

	private void UnhookPropertyChanged(T item) { }

}
