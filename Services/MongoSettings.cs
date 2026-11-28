namespace MonProjetMvc.Services;

public class MongoSettings
{
    public string ConnectionString { get; set; } = "";
    public string Database { get; set; } = "";
    public string ReviewsCollection { get; set; } = "reviews";
}