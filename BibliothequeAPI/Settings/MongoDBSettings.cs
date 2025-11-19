namespace BibliothequeAPI.Settings;

public class MongoDBSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
    public string UsersCollectionName { get; set; } = "users";
    public string BooksCollectionName { get; set; } = "books";
    public string BorrowsCollectionName { get; set; } = "borrows";
}
