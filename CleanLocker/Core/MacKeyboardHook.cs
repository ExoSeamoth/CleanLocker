using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace CleanLocker.Core;

public sealed partial class MacKeyboardHook : IKeyboardHook
{
    // Blocks the keyboard via a CoreGraphics event tap: while locked, key events are
    // swallowed (the callback returns NULL). The tap must live on a thread that runs
    // a run loop, so Lock starts one.
    // shortcut: requires the app to be a trusted Accessibility client, otherwise
    // CGEventTapCreate returns NULL and Lock returns PermissionDenied; upgrade to
    // prompting the user to grant access in System Settings if that happens.

    private const uint CgEventTapDefault = 0; // kCGHIDEventTap, kCGHeadInsertEventTap, kCGEventTapOptionDefault
    private const ulong EventMask = (1UL << 10) | (1UL << 11) | (1UL << 12); // keyDown, keyUp, flagsChanged
    private const uint TapDisabledByTimeout = 0xFFFFFFFE;
    private const uint TapDisabledByUserInput = 0xFFFFFFFF;

    private IntPtr _eventTap = IntPtr.Zero;
    private IntPtr _runLoop = IntPtr.Zero;
    private CgEventTapCallback? _callback;
    private Thread? _thread;
    private ManualResetEventSlim? _ready;
    private LockResult _result = LockResult.Failed;

    public bool IsLocked { get; private set; }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate IntPtr CgEventTapCallback(IntPtr proxy, uint type, IntPtr eventRef, IntPtr userInfo);

    [LibraryImport("/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics")]
    private static partial IntPtr CGEventTapCreate(uint tap, uint place, uint options, ulong eventsOfInterest, IntPtr callback, IntPtr userInfo);

    [LibraryImport("/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics")]
    private static partial void CGEventTapEnable(IntPtr tap, byte enable);

    [LibraryImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
    private static partial IntPtr CFRunLoopGetCurrent();

    [LibraryImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
    private static partial void CFRunLoopRun();

    [LibraryImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
    private static partial void CFRunLoopStop(IntPtr runLoop);

    public LockResult Lock()
    {
        if (IsLocked) return LockResult.Success;

        _callback = OnEvent;
        _ready = new ManualResetEventSlim(false);
        _thread = new Thread(RunTapLoop) { IsBackground = true, Name = "CleanLocker.MacTap" };
        _thread.Start();
        _ready.Wait(); // RunTapLoop sets this once the tap handle is assigned

        if (_eventTap == IntPtr.Zero)
        {
            _thread = null;
            _ready = null;
            _callback = null;
            return _result;
        }

        IsLocked = true;
        return LockResult.Success;
    }

    public void Unlock()
    {
        if (!IsLocked) return;

        if (_eventTap != IntPtr.Zero) CGEventTapEnable(_eventTap, 0);
        if (_runLoop != IntPtr.Zero) CFRunLoopStop(_runLoop);
        _thread?.Join(1000);

        _eventTap = IntPtr.Zero;
        _runLoop = IntPtr.Zero;
        _thread = null;
        _callback = null;
        IsLocked = false;
    }

    private void RunTapLoop()
    {
        try
        {
            _eventTap = CGEventTapCreate(CgEventTapDefault, CgEventTapDefault, CgEventTapDefault,
                EventMask, Marshal.GetFunctionPointerForDelegate(_callback!), IntPtr.Zero);
            _runLoop = CFRunLoopGetCurrent();
            _result = _eventTap == IntPtr.Zero ? LockResult.PermissionDenied : LockResult.Success;
        }
        catch
        {
            _eventTap = IntPtr.Zero;
            _result = LockResult.Failed;
        }
        finally
        {
            _ready?.Set();
        }

        if (_eventTap == IntPtr.Zero) return;

        CFRunLoopRun(); // blocks while the tap is active; Unlock stops it
    }

    private IntPtr OnEvent(IntPtr proxy, uint type, IntPtr eventRef, IntPtr userInfo)
    {
        if (type == TapDisabledByTimeout || type == TapDisabledByUserInput)
        {
            // The system disabled the tap (typically missing accessibility trust): re-enable it.
            if (_eventTap != IntPtr.Zero) CGEventTapEnable(_eventTap, 1);
            return eventRef;
        }

        return IsLocked ? IntPtr.Zero : eventRef; // NULL swallows the key event while locked
    }
}
