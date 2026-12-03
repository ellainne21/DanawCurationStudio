using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Danaw.App.Views;

// A small yes/no window in the app's style. Closes with true (confirm) or false (cancel).
public partial class ConfirmDialog : Window
{
    public ConfirmDialog()
    {
        InitializeComponent();
    }

    public ConfirmDialog(string title, string message, string confirmText) : this()
    {
        Title = title;
        this.FindControl<TextBlock>("HeadingText")!.Text = title;
        this.FindControl<TextBlock>("MessageText")!.Text = message;
        this.FindControl<Button>("ConfirmButton")!.Content = confirmText;
    }

    private void Confirm_Click(object? sender, RoutedEventArgs e) => Close(true);

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(false);
}