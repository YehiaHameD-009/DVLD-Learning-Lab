using System;
using System.Drawing;
using System.IO;
using Svg;

public static class IconHelper
{
    public static Image Load(string iconName, int size)
    {
        string iconPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "Icons",
            iconName
        );

        SvgDocument svg = SvgDocument.Open(iconPath);

        svg.Color = new SvgColourServer(Color.Black);

        return svg.Draw(size,size);
    }
}