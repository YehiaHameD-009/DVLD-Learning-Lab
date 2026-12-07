using Svg;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;



//public static Image Load(string iconName, int size)
//{
//    DirectoryInfo baseDirectory =
//        new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);

//    string projectFolder =
//        baseDirectory.Parent.Parent.FullName;

//    string iconPath = Path.Combine(
//        projectFolder,
//        "Icons",
//        iconName
//    );

//    SvgDocument svg = SvgDocument.Open(iconPath);

//    svg.Color = new SvgColourServer(Color.Black);

//    return svg.Draw(size, size);
//}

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

        int scale = 4;
        int highResolutionSize = size * scale;

        Image highResolutionImage =
            svg.Draw(highResolutionSize, highResolutionSize);

        Bitmap finalImage = new Bitmap(size, size);

        using (Graphics graphics = Graphics.FromImage(finalImage))
        {
            graphics.Clear(Color.Transparent);

            graphics.CompositingQuality =
                System.Drawing.Drawing2D.CompositingQuality.HighQuality;

            graphics.InterpolationMode =
                System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

            graphics.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.HighQuality;

            graphics.PixelOffsetMode =
                System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

            graphics.DrawImage(
                highResolutionImage,
                new Rectangle(0, 0, size, size)
            );
        }

        highResolutionImage.Dispose();

        return finalImage;
    }


    public static void DisableImageScaling(ToolStrip toolStrip)
    {
        foreach (ToolStripItem item in toolStrip.Items)
        {
            item.ImageScaling = ToolStripItemImageScaling.None;

            if (item is ToolStripDropDownItem dropDownItem)
            {
                DisableImageScaling(dropDownItem.DropDown);
            }
        }
    }
}

    

