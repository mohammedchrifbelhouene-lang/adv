namespace AdventureWorks.MAUI;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Register routes for navigation
        Routing.RegisterRoute(nameof(Views.UserDetailView), typeof(Views.UserDetailView));
        Routing.RegisterRoute(nameof(Views.UserListView), typeof(Views.UserListView));
    }
}