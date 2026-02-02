using Terminal.Gui.App;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace TUI_Demo;

public sealed class ExampleWindow : Runnable<Account>
{
    public ExampleWindow()
    {
        Title = $"Example App ({Application.QuitKey} to quit)";

        var usernameLabel = new Label { Text = "Username:" };

        var userNameText = new TextField
        {
            X = Pos.Right(usernameLabel) + 1,

            Width = Dim.Fill()
        };

        var passwordLabel = new Label
        { 
            Text = "Password:", 
            X = Pos.Left(usernameLabel), 
            Y = Pos.Bottom(usernameLabel) + 1 
        };

        var passwordText = new TextField
        {
            Secret = true,

            X = Pos.Left(userNameText),
            Y = Pos.Top(passwordLabel),
            Width = Dim.Fill()
        };
        
        var btnLogin = new Button
        {
            Text = "Login",
            Y = Pos.Bottom(passwordLabel) + 1,
            
            X = Pos.Center(),
            IsDefault = true
        };

        btnLogin.Accepting += (s, e) =>
        {
            if (userNameText.Text == "admin" && passwordText.Text == "password")
            {
                MessageBox.Query(App!, "Logging In", "Login Successful", "Ok");
                Result = new Account(userNameText.Text, passwordText.Text);
                App!.RequestStop();
            }
            else
            {
                MessageBox.ErrorQuery((s as View)?.App!, "Logging In", "Incorrect username or password", "Ok");
            }

            e.Handled = true;
        };
        
        Add(usernameLabel, userNameText, passwordLabel, passwordText, btnLogin);
    }
}