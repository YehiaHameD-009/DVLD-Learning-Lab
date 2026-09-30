using System;
using System.Drawing;
using System.IO;
using Svg;

public static class IconHelper
{
    public static Image Load(string iconName, int size)
    {
        DirectoryInfo baseDirectory =
            new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);

        string projectFolder =
            baseDirectory.Parent.Parent.FullName;

        string iconPath = Path.Combine(
            projectFolder,
            "Icons",
            iconName
        );

        SvgDocument svg = SvgDocument.Open(iconPath);

        svg.Color = new SvgColourServer(Color.Black);

        return svg.Draw(size, size);
    }
}