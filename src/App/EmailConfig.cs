public class EmailConfig {
    public string server { get; set; } = "";
    public int port { get; set; }
    public string user { get; set; } = "";
    public string password { get; set; } = "";
    public bool ssl { get; set; }
}

public class AppConfig {
    public string destination { get; set; } = "";
    public EmailConfig smtp { get; set; } = new EmailConfig();
    public string token { get; set; } = "";
    public int delay { get; set; } = 5000;
}