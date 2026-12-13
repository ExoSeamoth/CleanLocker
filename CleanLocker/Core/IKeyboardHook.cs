namespace CleanLocker.Core;

public enum LockResult
{
    Success,
    Unsupported,
    PermissionDenied,
    Failed
}

public interface IKeyboardHook
{
    public bool IsLocked { get; }

    public LockResult Lock();

    public void Unlock();
}