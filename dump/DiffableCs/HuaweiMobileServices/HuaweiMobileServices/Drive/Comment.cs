namespace HuaweiMobileServices.Drive;

public class Comment : JavaObjectWrapper
{
	internal class QuotedContent : JavaObjectWrapper
	{

		public QuotedContent(AndroidJavaObject javaObject) { }

		public QuotedContent() { }

		public QuotedContent Clone() { }

		public string GetContent() { }

		public string GetMimeType() { }

		public QuotedContent Set(string var1, AndroidJavaObject var2) { }

		public QuotedContent SetContent(string var1) { }

		public QuotedContent SetMimeType(string var1) { }

	}


	public Comment(AndroidJavaObject javaObject) { }

	public Comment() { }

	public Comment Clone() { }

	public string GetCategory() { }

	public DateTime GetCreatedTime() { }

	public User GetCreator() { }

	public bool GetDeleted() { }

	public string GetDescription() { }

	public DateTime GetEditedTime() { }

	public string GetHtmlDescription() { }

	public string GetId() { }

	public string GetPosition() { }

	public QuotedContent GetQuotedContent() { }

	public IList<Reply> GetReplies() { }

	public bool GetResolved() { }

	public Comment Set(string var1, AndroidJavaObject var2) { }

	public Comment SetCategory(string var1) { }

	public Comment SetCreatedTime(DateTime var1) { }

	public Comment SetCreator(User var1) { }

	public Comment SetDeleted(bool var1) { }

	public Comment SetDescription(string var1) { }

	public Comment SetEditedTime(DateTime var1) { }

	public Comment SetHtmlDescription(string var1) { }

	public Comment SetId(string var1) { }

	public Comment SetPosition(string var1) { }

	public Comment SetQuotedContent(QuotedContent var1) { }

	public Comment SetReplies(IList<Reply> var1) { }

	public Comment SetResolved(string var1, AndroidJavaObject var2) { }

}
