namespace WebApi.Configuration
{
    public class SecretOptions
    {
    //"MySecrets:ServiceApiKey": "12345",
    //"MySecrets:ConnectionString": "SomeConnectionString"
        public string ServiceApiKey { get; set; }
        public string ConnectionString { get; set; }
    }
}
