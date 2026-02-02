using System;
using Terminal.Gui.App;
using Terminal.Gui.Configuration;
using TUI_Demo;

ConfigurationManager.RuntimeConfig = """{ "Theme": "Amber Phosphor" }""";
ConfigurationManager.Enable(ConfigLocations.All);

using (var app = Application.Create().Init())
{
    AccountWindow.account = app.Run<ExampleWindow>().GetResult<Account>();
}

using (var app = Application.Create().Init())
{
    app.Run<AccountWindow>();
}