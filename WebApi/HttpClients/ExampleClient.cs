namespace WebApi.HttpClients
{
    internal sealed class ExampleClient(HttpClient client)
    {
        public IAsyncEnumerable<Comment?> GetCommentsAsync()
        {
            return client.GetFromJsonAsAsyncEnumerable<Comment>("/comments");
        }
    }

    public record class Comment(
    int PostId, int Id, string Name, string Email, string Body);
}
