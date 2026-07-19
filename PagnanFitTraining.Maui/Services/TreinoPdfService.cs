using PagnanFitTraining.Core.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PagnanFitTraining.Maui.Services;

/// <summary>Gera um PDF simples e legível de um treino, pra visualizar/imprimir/compartilhar.</summary>
public static class TreinoPdfService
{
    /// <summary>Gera o PDF do treino e retorna os bytes prontos para salvar em disco (via FileSaver, por exemplo).</summary>
    public static byte[] GerarPdfBytes(Treino treino)
    {
        return CriarDocumento(treino).GeneratePdf();
    }

    /// <summary>Mantido por compatibilidade: gera o PDF direto num caminho de arquivo.</summary>
    public static void GerarPdf(Treino treino, string caminhoArquivo)
    {
        CriarDocumento(treino).GeneratePdf(caminhoArquivo);
    }

    private static IDocument CriarDocumento(Treino treino)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(11));

                page.Header().Column(col =>
                {
                    col.Item().Text(treino.Nome).FontSize(22).Bold();
                    col.Item().Text($"{treino.FrequenciaSemanal}x por semana").FontSize(12).FontColor(QuestPDF.Helpers.Colors.Grey.Darken1);
                });

                page.Content().PaddingTop(15).Column(col =>
                {
                    foreach (var dia in treino.Dias.OrderBy(d => d.Ordem))
                    {
                        col.Item().PaddingTop(12).Text(dia.Titulo).FontSize(15).Bold();

                        col.Item().PaddingTop(4).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(1);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Text("Exercício").Bold();
                                header.Cell().AlignRight().Text("Séries x Reps").Bold();
                            });

                            foreach (var exercicio in dia.Exercicios.OrderBy(e => e.Ordem))
                            {
                                table.Cell().PaddingVertical(2).Text(exercicio.Exercicio.Nome);
                                table.Cell().PaddingVertical(2).AlignRight().Text(exercicio.SeriesRepeticoesTexto);
                            }
                        });
                    }
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Gerado pelo PagnanFitTraining em ").FontSize(9).FontColor(QuestPDF.Helpers.Colors.Grey.Medium);
                    text.Span(DateTime.Now.ToString("dd/MM/yyyy")).FontSize(9).FontColor(QuestPDF.Helpers.Colors.Grey.Medium);
                });
            });
        });
    }
}
