using Terminal.Gui.App;
using Terminal.Gui.Views;

namespace TUI_Demo;

public class AccountWindow : Runnable
{
    public static Account account;
    
    public AccountWindow()
    {
        Title = $"Example App ({Application.QuitKey} to quit)";

        var label = new Label()
        {
            Text = $"{account.Login} {account.Password}"
        };
        
        Add(label);
    }
}