using Mde.Project.Mobile.Core.Interfaces;
using Mde.Project.Mobile.Pages;
using Mde.Project.Mobile.ViewModels;

namespace Mde.Project.Mobile
{
    public partial class AppShell : Shell
    {
        private readonly IFirebaseAuthService _authService;
        private readonly IServiceProvider _services;

        public AppShell(IServiceProvider services)
        {
            InitializeComponent();
            Routing.RegisterRoute("BookDetailPage", typeof(Mde.Project.Mobile.Pages.BookDetailPage));
            Routing.RegisterRoute("BookEditPage", typeof(Mde.Project.Mobile.Pages.BookEditPage));
            Routing.RegisterRoute("ImportExportPage", typeof(ImportExportPage));
            Routing.RegisterRoute("RegisterPage", typeof(RegisterPage));
            Routing.RegisterRoute("ProfilePage", typeof(ProfilePage));
            Routing.RegisterRoute("LoginPage", typeof(LoginPage));


            _services = services;
            _authService = services.GetRequiredService<IFirebaseAuthService>();

            SetInitialMenu();

            _ = Task.Run(async () => await SetMenuAsync());
        }

        private void SetInitialMenu()
        {
            var login = new FlyoutItem
            {
                Title = "Login",
                Icon = "login.png",
                Items =
                {
                    new ShellContent
                    {
                        Title = "Login",
                        ContentTemplate = new DataTemplate(() =>
                            new Mde.Project.Mobile.Pages.LoginPage(_services.GetRequiredService<LoginViewModel>())),
                        Route = "LoginPage"
                    }
                }
            };
            Items.Add(login);
            CurrentItem = login;
        }

        public async Task SetMenuAsync()
        {
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                Items.Clear();
                bool isLoggedIn = await _authService.IsUserLoggedInAsync();

                if (isLoggedIn)
                {
                    var home = new FlyoutItem
                    {
                        Title = "Home",
                        Icon = "home.png",
                        Items =
                        {
                            new ShellContent
                            {
                                Title = "Home",
                                ContentTemplate = new DataTemplate(() =>
                                    new Mde.Project.Mobile.Pages.MainPage(_services.GetRequiredService<MainViewModel>())),
                                Route = "MainPage"
                            }
                        }
                    };
                    Items.Add(home);

                    var addItem = new FlyoutItem
                    {
                        Title = "Toevoegen",
                        Icon = "add.png",
                        Items =
                        {
                            new ShellContent
                            {
                                Title = "Item Toevoegen",
                                ContentTemplate = new DataTemplate(() =>
                                    new Mde.Project.Mobile.Pages.AddItemPage(_services.GetRequiredService<AddItemViewModel>())),
                                Route = "AddItemPage"
                            }
                        }
                    };
                    Items.Add(addItem);

                    var collectie = new FlyoutItem
                    {
                        Title = "Collectie",
                        Icon = "collectie.png",
                        Items =
                        {
                            new ShellContent
                            {
                                Title = "Collectie",
                                ContentTemplate = new DataTemplate(() =>
                                    new Mde.Project.Mobile.Pages.CollectionPage(_services.GetRequiredService<CollectionViewModel>())),
                                Route = "CollectionPage"
                            }
                        }
                    };
                    Items.Add(collectie);

                    var stats = new FlyoutItem
                    {
                        Title = "Statistieken",
                        Icon = "stats.png",
                        Items =
                        {
                            new ShellContent
                            {
                                Title = "Statistieken",
                                ContentTemplate = new DataTemplate(() =>
                                    new Mde.Project.Mobile.Pages.StatsPage(_services.GetRequiredService<StatsViewModel>())),
                                Route = "StatsPage"
                            }
                        }
                    };
                    Items.Add(stats);

                    var importExport = new FlyoutItem
                    {
                        Title = "Import / Export",
                        Icon = "importexport.png",
                        Items =
                        {
                            new ShellContent
                            {
                                Title = "Import / Export",
                                ContentTemplate = new DataTemplate(() => new ImportExportPage(_services.GetRequiredService<ImportExportViewModel>())),
                                Route = "ImportExportPage"
                            }
                        }
                    };
                    Items.Add(importExport);

                    var profiel = new FlyoutItem
                    {
                        Title = "Profiel",
                        Icon = "profile.png",
                        Items =
                        {
                            new ShellContent
                            {
                                Title = "Gebruikersprofiel",
                                ContentTemplate = new DataTemplate(() =>
                                    new Mde.Project.Mobile.Pages.ProfilePage(_services.GetRequiredService<ProfilePageViewModel>())),
                                Route = "ProfilePage"
                            }
                        }
                    };
                    Items.Add(profiel);

                    var logout = new MenuItem
                    {
                        Text = "Loguit",
                        IconImageSource = "logout.png"
                    };
                    logout.Clicked += OnLogoutClicked;
                    Items.Add(logout);

                    if (Items.Count > 0 && Items[0] is FlyoutItem homeItem)
                    {
                        CurrentItem = homeItem;
                        await GoToAsync("//MainPage");
                    }
                }
                else
                {
                    var login = new FlyoutItem
                    {
                        Title = "Login",
                        Icon = "login.png",
                        Items =
                        {
                            new ShellContent
                            {
                                Title = "Login",
                                ContentTemplate = new DataTemplate(() =>
                                    new Mde.Project.Mobile.Pages.LoginPage(_services.GetRequiredService<LoginViewModel>())),
                                Route = "LoginPage"
                            }
                        }
                    };
                    var register = new FlyoutItem
                    {
                        Title = "Registreren",
                        Icon = "register.png",
                        Items =
                        {
                            new ShellContent
                            {
                                Title = "Registreren",
                                ContentTemplate = new DataTemplate(() =>
                                    new Mde.Project.Mobile.Pages.RegisterPage(_services.GetRequiredService<RegisterViewModel>())),
                                Route = "RegisterPage"
                            }
                        }
                    };
                    Items.Add(login);
                    Items.Add(register);

                    if (Items.Count > 0 && Items[0] is FlyoutItem loginItem)
                    {
                        CurrentItem = loginItem;
                        await GoToAsync("//LoginPage");
                    }
                }
            });
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            try
            {
                await _authService.LogoutAsync();
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await SetMenuAsync();
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Logout error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }
    }
}
