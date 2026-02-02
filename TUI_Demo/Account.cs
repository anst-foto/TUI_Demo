namespace TUI_Demo;

/*public class Account
{
    public required string Login { get; init; }
    public required string Password { get; init; }
}*/
public record Account(string Login, string Password);