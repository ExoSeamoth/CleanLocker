namespace CleanLocker.Core;

public sealed class MockKeyboardHook: IKeyboardHook
{
    public bool IsLocked { get; private set; }

    public LockResult Lock()
    {
        IsLocked = true;
        return LockResult.Success;
    }

    public void Unlock()
    {
        IsLocked = false;
    }
}