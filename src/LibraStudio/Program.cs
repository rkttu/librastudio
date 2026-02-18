// Copyright 2026 rkttu
// Licensed under the GNU Affero General Public License v3.0 or later

using Aprillz.MewUI;
using LibraStudio.Shell;

// Configure graphics backend based on the current OS
Application.DefaultGraphicsBackend = OperatingSystem.IsWindows()
    ? GraphicsBackend.Direct2D
    : GraphicsBackend.OpenGL;

// Set default theme
ThemeManager.Default = ThemeVariant.Dark;
ThemeManager.DefaultAccent = Accent.Blue;

// Create and run the main window
var window = MainWindow.Create();
Application.Run(window);
