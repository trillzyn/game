using System;
using Windows.UI.ViewManagement;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Microsoft.Web.WebView2.Core;
namespace SheepysWorld {
  public sealed partial class MainPage : Page {
    const string StartUrl = "https://sheepys-world-xbox-preview.juvilu-platform.workers.dev/sheepys-world";
    bool initialized;
    public MainPage() {
      InitializeComponent();
      ApplicationView.GetForCurrentView().SetDesiredBoundsMode(ApplicationViewBoundsMode.UseCoreWindow);
      Loaded += async (s,e) => { if (!initialized) await StartAsync(); };
    }
    async System.Threading.Tasks.Task StartAsync() {
      Loading.Visibility = Visibility.Visible; Retry.Visibility = Visibility.Collapsed;
      Status.Text = "Preparing your adventure...";
      try {
        if (!initialized) {
          await Game.EnsureCoreWebView2Async();
          var core = Game.CoreWebView2;
          core.Settings.AreDefaultContextMenusEnabled = false;
          core.Settings.AreDevToolsEnabled = false;
          core.Settings.IsZoomControlEnabled = false;
          core.NavigationStarting += (s,e) => { if (!Uri.TryCreate(e.Uri, UriKind.Absolute, out var uri) || uri.Scheme != "https" || uri.Host != new Uri(StartUrl).Host) e.Cancel = true; };
          core.NewWindowRequested += (s,e) => { e.Handled = true; };
          core.NavigationCompleted += (s,e) => { if(e.IsSuccess){ Loading.Visibility=Visibility.Collapsed; Game.Focus(FocusState.Programmatic); } else ShowError("Couldn't load the adventure. Check your internet connection."); };
          initialized = true;
        }
        Game.CoreWebView2.Navigate(StartUrl);
      } catch (Exception e) { ShowError("The Xbox web runtime could not start: " + e.Message); }
    }
    void ShowError(string message) { Loading.Visibility = Visibility.Visible; Status.Text = message; Retry.Visibility = Visibility.Visible; Retry.Focus(FocusState.Programmatic); }
    async void Retry_Click(object sender, RoutedEventArgs args) { await StartAsync(); }
  }
}