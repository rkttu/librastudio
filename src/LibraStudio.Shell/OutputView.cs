// Copyright 2026 rkttu
// Licensed under the GNU Affero General Public License v3.0 or later

using System.Text;
using Aprillz.MewUI;
using Aprillz.MewUI.Controls;

namespace LibraStudio.Shell;

/// <summary>
/// The Output tool window: an append-only monospace log surface used to report
/// solution/project load results and other shell diagnostics.
/// </summary>
public sealed class OutputView
{
    private readonly StringBuilder _buffer = new();
    private readonly TextBlock _textBlock;
    private readonly Border _root;

    public OutputView()
    {
        _textBlock = new TextBlock
        {
            Text = string.Empty,
            FontFamily = "Consolas",
            FontSize = 12,
            TextWrapping = TextWrapping.Wrap,
        };

        _root = new Border()
            .WithTheme((t, b) => b.Background(t.Palette.ContainerBackground))
            .Padding(8)
            .Child(
                new ScrollViewer()
                    .VerticalScroll(ScrollMode.Auto)
                    .Content(_textBlock));
    }

    /// <summary>The UI element to host inside a dock pane.</summary>
    public UIElement Root => _root;

    /// <summary>Appends a line to the output log.</summary>
    public void AppendLine(string line)
    {
        _buffer.AppendLine(line);
        _textBlock.Text = _buffer.ToString();
    }

    /// <summary>Clears the output log.</summary>
    public void Clear()
    {
        _buffer.Clear();
        _textBlock.Text = string.Empty;
    }
}
