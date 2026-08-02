using Microsoft.Maui.Graphics;

namespace PagnanFitTraining.Maui.Controls;

public class GraficoLinhaDrawable : IDrawable
{
    private readonly IReadOnlyList<(double Valor, bool EhRecorde)> _pontos;

    private static readonly Color CorLinha = Color.FromArgb("#7C6FEB");
    private static readonly Color CorArea = Color.FromArgb("#2E7C6FEB");
    private static readonly Color CorRecorde = Color.FromArgb("#E0C24A");
    private static readonly Color CorGrade = Color.FromArgb("#3A3A44");
    private static readonly Color CorTexto = Color.FromArgb("#8A8A96");

    public GraficoLinhaDrawable(IReadOnlyList<(double Valor, bool EhRecorde)> pontos)
    {
        _pontos = pontos;
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (_pontos.Count == 0)
            return;

        const float margemEsq = 34f;
        const float margemDir = 10f;
        const float margemTopo = 10f;
        const float margemBaixo = 16f;

        var x0 = margemEsq;
        var x1 = dirtyRect.Width - margemDir;
        var y0 = margemTopo;
        var y1 = dirtyRect.Height - margemBaixo;

        var min = _pontos.Min(p => p.Valor);
        var max = _pontos.Max(p => p.Valor);
        if (Math.Abs(max - min) < 0.0001)
        {
            max = min + 1;
            min = Math.Max(0, min - 1);
        }

        canvas.FontSize = 9;
        canvas.FontColor = CorTexto;

        for (var i = 0; i < 3; i++)
        {
            var t = i / 2f;
            var valor = min + (max - min) * t;
            var y = y1 - (y1 - y0) * t;

            canvas.StrokeColor = CorGrade;
            canvas.StrokeSize = 1;
            canvas.DrawLine(x0, y, x1, y);

            canvas.DrawString(valor.ToString("0.#"), 0, y - 6, margemEsq - 6, 12,
                HorizontalAlignment.Right, VerticalAlignment.Center);
        }

        var pts = new PointF[_pontos.Count];
        for (var i = 0; i < _pontos.Count; i++)
        {
            var tx = _pontos.Count == 1 ? 0.5f : (float)i / (_pontos.Count - 1);
            var ty = (float)((_pontos[i].Valor - min) / (max - min));
            var x = x0 + (x1 - x0) * tx;
            var y = y1 - (y1 - y0) * ty;
            pts[i] = new PointF(x, y);
        }

        if (_pontos.Count >= 2)
        {
            var area = new PathF();
            area.MoveTo(pts[0].X, y1);
            foreach (var p in pts)
                area.LineTo(p.X, p.Y);
            area.LineTo(pts[^1].X, y1);
            area.Close();

            canvas.FillColor = CorArea;
            canvas.FillPath(area);

            var linha = new PathF();
            linha.MoveTo(pts[0].X, pts[0].Y);
            for (var i = 1; i < pts.Length; i++)
                linha.LineTo(pts[i].X, pts[i].Y);

            canvas.StrokeColor = CorLinha;
            canvas.StrokeSize = 2.5f;
            canvas.StrokeLineJoin = LineJoin.Round;
            canvas.StrokeLineCap = LineCap.Round;
            canvas.DrawPath(linha);
        }

        for (var i = 0; i < pts.Length; i++)
        {
            var ehRecorde = _pontos[i].EhRecorde;
            canvas.FillColor = ehRecorde ? CorRecorde : CorLinha;
            canvas.FillCircle(pts[i].X, pts[i].Y, ehRecorde ? 5f : 3.5f);
        }
    }
}
