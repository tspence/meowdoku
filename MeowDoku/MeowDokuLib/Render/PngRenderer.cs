using MeowDoku.Data;
using SkiaSharp;

namespace MeowDoku.Render;

public class PngRenderer
{
    private static readonly SKColor[] StandardColors =
    [
        SKColors.Yellow, 
        SKColors.HotPink, 
        SKColors.BlueViolet, 
        SKColors.Teal,
        SKColors.LimeGreen, 
        SKColors.Orange, 
        SKColors.LightPink,
        SKColors.DodgerBlue,
        SKColors.SaddleBrown,
        SKColors.DarkGray,
        SKColors.Black,
    ];

    public static void RenderBoard(Solution solution, string filename)
    {
        using var surface = CreateBoard(solution.Source);
        
        // Now draw cats and Xs on squares as per the analysis
        using (var font = new SKFont { Size = 64.0f })
        using (var paint1 = new SKPaint()
               {
                   IsAntialias = true,
                   Color = SKColors.White,
                   IsStroke = false,
               })
        using (var paint2 = new SKPaint()
               {
                   IsAntialias = true,
                   Color = SKColors.Black,
                   IsStroke = false,
               })
            
        // Paint each cat
        foreach (var cat in solution.Cats)
        {
            int x = cat.Col * 100;
            int y = cat.Row * 100;
            surface.Canvas.DrawText("C", x + 52, y + 74, SKTextAlign.Center, font, paint2);
            surface.Canvas.DrawText("C", x + 50, y + 72, SKTextAlign.Center, font, paint1);
        }

        // Save it to an image we can look at
        using var image = surface.Snapshot();
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        using var stream = File.OpenWrite($"{filename}.png");
        data.SaveTo(stream);
    }
    
    public static void RenderBoard(Analysis analysis, string filename)
    {
        using var surface = CreateBoard(analysis.Source);
        
        // Now draw cats and Xs on squares as per the analysis
        using (var font = new SKFont { Size = 64.0f })
        using (var paint = new SKPaint()
               {
                   IsAntialias = true,
                   Color = new SKColor(0x42, 0x81, 0xA4),
                   IsStroke = false,
               })

        for (int row = 0; row < analysis.Source.Size; row++)
        {
            for (int col = 0; col < analysis.Source.Size; col++)
            {
                int x = col * 100;
                int y = row * 100;
                if (analysis.PlacedCats.Any(c => c.Row == row && c.Col == col))
                {
                    surface.Canvas.DrawText("C", x + 50, y + 74, SKTextAlign.Center, font, paint);
                } 
                else if (analysis.Cells[row, col])
                {
                    surface.Canvas.DrawText("X", x + 50, y + 74, SKTextAlign.Center, font, paint);
                }
            }
        }

        // Save it to an image we can look at
        using var image = surface.Snapshot();
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        using var stream = File.OpenWrite($"{filename}.png");
        data.SaveTo(stream);
    }

    private static SKSurface CreateBoard(Puzzle source)
    {
        // Our board will be 100 pixels for each cell
        var info = new SKImageInfo(100 * source.Size, 100 * source.Size, SKColorType.Rgba8888,
            SKAlphaType.Premul);
        var surface = SKSurface.Create(info);
        var canvas = surface.Canvas;

        // Clear with transparent background (or use SKColors.White for solid)
        canvas.Clear(SKColors.AntiqueWhite);

        // Fill each cells
        for (int row = 0; row < source.Size; row++)
        {
            for (int col = 0; col < source.Size; col++)
            {
                // Set fill color based on positions in the color list
                using var fillPaint = new SKPaint
                {
                    Color = StandardColors[source.Board[row, col]],
                    IsAntialias = true,
                    Style = SKPaintStyle.Fill,
                };

                // Choose rectangle positions
                var x = col * 100;
                var y = row * 100;
                var rect = new SKRect(x + 10, y + 10, x + 90, y + 90);
                canvas.DrawRoundRect(rect, 30, 30, fillPaint);
            }
        }

        return surface;
    }
}