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

    public static async Task RenderBoard(Puzzle puzzle, Analysis? analysis, int dimension, string filename)
    {
        var bytes = RenderBoard(puzzle, analysis, dimension);
        await File.WriteAllBytesAsync(filename, bytes);
    }

    public static byte[] RenderBoard(Puzzle source, Analysis? analysis, int dimension)
    {
        var half = dimension / 2;
        var textBottom = (int)(dimension * 0.74f);
        using var surface = CreateBoard(source, dimension);
        
        // Now draw cats and Xs on squares as per the analysis
        using (var font = new SKFont { Size = dimension * 0.64f })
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
            
        // Paint each cat and X
            for (int row = 0; row < source.Size; row++)
            {
                for (int col = 0; col < source.Size; col++)
                {
                    int x = col * dimension;
                    int y = row * dimension;
                    if (source.Cats.Any(c => c.Row == row && c.Col == col)
                        || (analysis != null && analysis.PlacedCats.Any(c => c.Row == row && c.Col == col)))
                    {
                        surface.Canvas.DrawText("C", x + half + 1, y + textBottom + 1, SKTextAlign.Center, font,
                            paint2);
                        surface.Canvas.DrawText("C", x + half, y + textBottom, SKTextAlign.Center, font, paint1);
                    }
                    else if (analysis != null && analysis.Cells[row, col])
                    {
                        surface.Canvas.DrawText("X", x + half + 1, y + textBottom + 1, SKTextAlign.Center, font,
                            paint2);
                        surface.Canvas.DrawText("X", x + half, y + textBottom, SKTextAlign.Center, font, paint1);
                    }
                }
            }

        // Save it to an image we can look at
        using var image = surface.Snapshot();
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }
    
    private static SKSurface CreateBoard(Puzzle source, int dimension)
    {
        int topEdge = dimension / 10;
        int bottomEdge = dimension - topEdge;
        int round = topEdge * 3;
        
        // Our board will be 100 pixels for each cell
        var info = new SKImageInfo(dimension * source.Size, dimension * source.Size, SKColorType.Rgba8888,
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
                var x = col * dimension;
                var y = row * dimension;
                var rect = new SKRect(x + topEdge, y + topEdge, x + bottomEdge, y + bottomEdge);
                canvas.DrawRoundRect(rect, round, round, fillPaint);
            }
        }

        return surface;
    }
}