// The update progress dialog in a window of its own (while the main window is hidden); see UpdateProgressCard for the card.

using Avalonia.Controls;
using AnyConvert.App.Services;
using AnyConvert.Core.Localization;

namespace AnyConvert.App.Views;

/// <summary>
/// Dialog box showing the progress bar and status while downloading an update, for when the main window is not on
/// screen. The content is <see cref="UpdateProgressPanel"/>.
/// </summary>
public partial class UpdateProgressWindow : Window
{
    public UpdateProgressWindow()
    {
        InitializeComponent();
        Motion.Track(this);
        UiZoom.Track(this);
        ProgressPanel.CloseRequested += (_, _) => Close();
        Closed += (_, _) => ProgressPanel.Unbind();
    }

    public UpdateProgressWindow(UpdateService updates, ILocalizer loc) : this()
    {
        Title = loc["app.name"];
        ProgressPanel.Bind(updates, loc);
    }

    internal ProgressBar ProgressBar => ProgressPanel.ProgressBar;

    internal TextBlock PercentText => ProgressPanel.PercentText;

    internal TextBlock StatusText => ProgressPanel.StatusText;
}
