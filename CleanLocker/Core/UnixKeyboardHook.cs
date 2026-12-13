using System;
using System.Runtime.InteropServices;

namespace CleanLocker.Core;

public sealed partial class UnixKeyboardHook : IKeyboardHook
{
    // Blocks the keyboard via X11's XGrabKeyboard: while the grab is active, all key
    // events go to a small hidden window owned by this app and nowhere else.
    // The grab dies with the X connection, so a killed app can never leave the
    // keyboard locked.
    // shortcut: X11 only; on Wayland Lock returns Unsupported instead of a
    // partial XWayland grab, upgrade when a stable Wayland input-grab API exists.

    private const int CurrentTime = 0;
    private const int GrabModeAsync = 1;
    private const int GrabSuccess = 0;

    private IntPtr _display = IntPtr.Zero;
    private IntPtr _grabWindow = IntPtr.Zero;

    public bool IsLocked { get; private set; }

    [LibraryImport("libX11.so.6")]
    private static partial IntPtr XOpenDisplay(IntPtr displayName);

    [LibraryImport("libX11.so.6")]
    private static partial int XDefaultScreen(IntPtr display);

    [LibraryImport("libX11.so.6")]
    private static partial IntPtr XRootWindow(IntPtr display, int screen);

    [LibraryImport("libX11.so.6")]
    private static partial IntPtr XCreateSimpleWindow(IntPtr display, IntPtr parent, int x, int y, uint width, uint height, uint borderWidth, ulong border, ulong background);

    [LibraryImport("libX11.so.6")]
    private static partial void XMapWindow(IntPtr display, IntPtr window);

    [LibraryImport("libX11.so.6")]
    private static partial void XSync(IntPtr display, int discard);

    [LibraryImport("libX11.so.6")]
    private static partial int XGrabKeyboard(IntPtr display, IntPtr grabWindow, int ownerEvents, int pointerMode, int keyboardMode, uint time);

    [LibraryImport("libX11.so.6")]
    private static partial void XUngrabKeyboard(IntPtr display, uint time);

    [LibraryImport("libX11.so.6")]
    private static partial void XUnmapWindow(IntPtr display, IntPtr window);

    [LibraryImport("libX11.so.6")]
    private static partial void XDestroyWindow(IntPtr display, IntPtr window);

    [LibraryImport("libX11.so.6")]
    private static partial void XCloseDisplay(IntPtr display);

    public LockResult Lock()
    {
        if (IsLocked) return LockResult.Success;
        if (IsWayland()) return LockResult.Unsupported;

        try
        {
            _display = XOpenDisplay(IntPtr.Zero); // NULL means "use $DISPLAY"
            if (_display == IntPtr.Zero)
                return LockResult.Failed;

            IntPtr root = XRootWindow(_display, XDefaultScreen(_display));
            // A hidden 1x1 window is needed because the grab window must be viewable.
            _grabWindow = XCreateSimpleWindow(_display, root, -100, -100, 1, 1, 0, 0, 0);
            if (_grabWindow == IntPtr.Zero)
            {
                ReleaseDisplay(false);
                return LockResult.Failed;
            }

            XMapWindow(_display, _grabWindow);
            XSync(_display, 0); // wait until the window is viewable, otherwise the grab fails

            if (XGrabKeyboard(_display, _grabWindow, 0 /*ownerEvents=false*/, GrabModeAsync, GrabModeAsync, CurrentTime) != GrabSuccess)
            {
                ReleaseDisplay(false);
                return LockResult.Failed;
            }

            IsLocked = true;
            return LockResult.Success;
        }
        catch (DllNotFoundException)
        {
            ReleaseDisplay(false);
            return LockResult.Unsupported; // no libX11 on this system
        }
        catch
        {
            ReleaseDisplay(false);
            return LockResult.Failed;
        }
    }

    public void Unlock()
    {
        if (!IsLocked) return;

        ReleaseDisplay(true);
        IsLocked = false;
    }

    private void ReleaseDisplay(bool ungrab)
    {
        if (_display != IntPtr.Zero)
        {
            if (ungrab) XUngrabKeyboard(_display, CurrentTime);
            if (_grabWindow != IntPtr.Zero)
            {
                XUnmapWindow(_display, _grabWindow);
                XDestroyWindow(_display, _grabWindow);
            }
            XCloseDisplay(_display);
        }

        _display = IntPtr.Zero;
        _grabWindow = IntPtr.Zero;
    }

    private static bool IsWayland() =>
        string.Equals(Environment.GetEnvironmentVariable("XDG_SESSION_TYPE"), "wayland", StringComparison.OrdinalIgnoreCase)
        || !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("WAYLAND_DISPLAY"));
}
