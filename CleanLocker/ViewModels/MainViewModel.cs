using Avalonia.Media;
using CleanLocker.Assets.Lang;
using CleanLocker.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CleanLocker.ViewModels;

public partial class MainViewModel(IKeyboardHook keyboardHook) : ObservableObject
{
    private const string _keyboardIcon =
        "M 4 3 C 2.3552972 3 1 4.3552972 1 6 L 1 18 C 1 19.644703 2.3552972 21 4 21 L 20 21 C 21.644703 21 23 19.644703 23 18 L 23 6 C 23 4.3552972 21.644703 3 20 3 L 4 3 z M 4 5 L 20 5 C 20.571297 5 21 5.4287028 21 6 L 21 18 C 21 18.571297 20.571297 19 20 19 L 4 19 C 3.4287028 19 3 18.571297 3 18 L 3 6 C 3 5.4287028 3.4287028 5 4 5 z M 6 7 A 1 1 0 0 0 5 8 A 1 1 0 0 0 6 9 L 6.0097656 9 A 1 1 0 0 0 7.0097656 8 A 1 1 0 0 0 6.0097656 7 L 6 7 z M 10 7 A 1 1 0 0 0 9 8 A 1 1 0 0 0 10 9 L 10.009766 9 A 1 1 0 0 0 11.009766 8 A 1 1 0 0 0 10.009766 7 L 10 7 z M 14 7 A 1 1 0 0 0 13 8 A 1 1 0 0 0 14 9 L 14.009766 9 A 1 1 0 0 0 15.009766 8 A 1 1 0 0 0 14.009766 7 L 14 7 z M 18 7 A 1 1 0 0 0 17 8 A 1 1 0 0 0 18 9 L 18.009766 9 A 1 1 0 0 0 19.009766 8 A 1 1 0 0 0 18.009766 7 L 18 7 z M 8 11 A 1 1 0 0 0 7 12 A 1 1 0 0 0 8 13 L 8.0097656 13 A 1 1 0 0 0 9.0097656 12 A 1 1 0 0 0 8.0097656 11 L 8 11 z M 12 11 A 1 1 0 0 0 11 12 A 1 1 0 0 0 12 13 L 12.009766 13 A 1 1 0 0 0 13.009766 12 A 1 1 0 0 0 12.009766 11 L 12 11 z M 16 11 A 1 1 0 0 0 15 12 A 1 1 0 0 0 16 13 L 16.009766 13 A 1 1 0 0 0 17.009766 12 A 1 1 0 0 0 16.009766 11 L 16 11 z M 7 15 A 1 1 0 0 0 6 16 A 1 1 0 0 0 7 17 L 17 17 A 1 1 0 0 0 18 16 A 1 1 0 0 0 17 15 L 7 15 z";

    private const string _keyboardOffIcon =
        "M 2 1 A 1 1 0 0 0 1.2929688 1.2929688 A 1 1 0 0 0 1.2929688 2.7070312 L 2.1953125 3.609375 C 1.4708304 4.1593067 1 5.0295544 1 6 L 1 18 C 1 19.64501 2.3549904 21 4 21 L 19.585938 21 L 21.292969 22.707031 A 1 1 0 0 0 22.707031 22.707031 A 1 1 0 0 0 22.707031 21.292969 L 20.716797 19.302734 A 1 1 0 0 0 20.697266 19.283203 L 16.716797 15.302734 A 1 1 0 0 0 16.697266 15.283203 L 4.7167969 3.3027344 A 1 1 0 0 0 4.6972656 3.2832031 L 2.7070312 1.2929688 A 1 1 0 0 0 2 1 z M 9.6894531 3 A 1 1 0 0 0 8.6894531 4 A 1 1 0 0 0 9.6894531 5 L 20 5 C 20.564129 5 21 5.4358706 21 6 L 21 16.410156 A 1 1 0 0 0 22 17.410156 A 1 1 0 0 0 23 16.410156 L 23 6 C 23 4.3549935 21.645006 3.0000052 20 3 L 9.6894531 3 z M 3.6464844 5.0605469 L 5.6601562 7.0742188 A 1 1 0 0 0 5.0410156 8 A 1 1 0 0 0 6.0410156 9 L 6.0507812 9 A 1 1 0 0 0 6.9726562 8.3867188 L 13.585938 15 L 7 15 A 1 1 0 0 0 6 16 A 1 1 0 0 0 7 17 L 15.585938 17 L 17.585938 19 L 4 19 C 3.4358706 19 3 18.564129 3 18 L 3 6 C 3 5.5609958 3.2635334 5.199238 3.6464844 5.0605469 z M 14 7 A 1 1 0 0 0 13 8 A 1 1 0 0 0 14 9 L 14.009766 9 A 1 1 0 0 0 15.009766 8 A 1 1 0 0 0 14.009766 7 L 14 7 z M 18 7 A 1 1 0 0 0 17 8 A 1 1 0 0 0 18 9 L 18.009766 9 A 1 1 0 0 0 19.009766 8 A 1 1 0 0 0 18.009766 7 L 18 7 z M 8.0195312 11.003906 A 1 1 0 0 0 7.0195312 12.003906 A 1 1 0 0 0 8.0195312 13.003906 L 8.0292969 13.003906 A 1 1 0 0 0 9.0292969 12.003906 A 1 1 0 0 0 8.0292969 11.003906 L 8.0195312 11.003906 z";

    public StreamGeometry IconData =>
        IsKeyboardLocked ? StreamGeometry.Parse(_keyboardOffIcon) : StreamGeometry.Parse(_keyboardIcon);

    public string Title => IsKeyboardLocked ? Locale.TitleLocked : Locale.TitleUnlocked;
    public string Description => IsKeyboardLocked ? Locale.DescriptionLocked : Locale.DescriptionUnlocked;
    public string Button => IsKeyboardLocked ? Locale.ButtonLocked : Locale.ButtonUnlocked;
    public string Hint => ErrorMessage ?? (IsKeyboardLocked ? Locale.HintLocked : Locale.HintUnlocked);
    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Hint))]
    [NotifyPropertyChangedFor(nameof(HasError))]
    public partial string? ErrorMessage { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IconData))]
    [NotifyPropertyChangedFor(nameof(Title))]
    [NotifyPropertyChangedFor(nameof(Description))]
    [NotifyPropertyChangedFor(nameof(Button))]
    [NotifyPropertyChangedFor(nameof(Hint))]
    public partial bool IsKeyboardLocked { get; private set; }

    [RelayCommand]
    private void LockUnlock()
    {
        if (IsKeyboardLocked)
        {
            keyboardHook.Unlock();
            IsKeyboardLocked = false;
            ErrorMessage = null;
            return;
        }

        var result = keyboardHook.Lock();
        IsKeyboardLocked = keyboardHook.IsLocked;
        ErrorMessage = result switch
        {
            LockResult.Success => null,
            LockResult.Unsupported => Locale.LockFailedUnsupported,
            LockResult.PermissionDenied => Locale.LockFailedPermission,
            _ => Locale.LockFailed
        };
    }

    public void ForceUnlock()
    {
        keyboardHook.Unlock();
        IsKeyboardLocked = false;
        ErrorMessage = null;
    }
}