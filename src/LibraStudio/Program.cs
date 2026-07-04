// Copyright 2026 rkttu
// Licensed under the GNU Affero General Public License v3.0 or later

using Aprillz.MewUI;
using LibraStudio.Shell;

// Register the platform host and graphics backend for the current OS.
// MewUI 0.18+ requires an explicit platform + backend registration
// (Windows → Win32 host + Direct2D; Linux → X11 host + MewVG OpenGL).
if (OperatingSystem.IsWindows())
{
    Win32Platform.Register();
    Direct2DBackend.Register();
}
else
{
    X11Platform.Register();
    MewVGX11Backend.Register();
}

// Set default theme
ThemeManager.Default = ThemeVariant.Dark;
ThemeManager.DefaultAccent = Accent.Blue;

// Create and run the main window (optionally opening a solution/project from args)
var window = MainWindow.Create(args);
Application.Run(window);
