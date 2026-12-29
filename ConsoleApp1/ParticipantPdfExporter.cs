using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ConsoleApp1;

internal sealed class ParticipantPdfExporter
{
    private static Stream? _registeredFontStream;

    public void Export(string filePath, Participant[] participants)
    {
        RegisterTurkishFont();
        Document.Create(document => document.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(30);
            page.DefaultTextStyle(style => style.FontFamily("Arial").FontSize(10));
            page.Header().PaddingBottom(12).Text("Gezi Katılımcı Listesi")
                .SemiBold().FontSize(18).FontColor(Colors.Blue.Medium);
            page.Content().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(48);
                    columns.RelativeColumn(3);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(2);
                });

                table.Header(header =>
                {
                    header.Cell().Element(HeaderCell).Text("Sıra No");
                    header.Cell().Element(HeaderCell).Text("Ad Soyad");
                    header.Cell().Element(HeaderCell).Text("T.C.");
                    header.Cell().Element(HeaderCell).Text("Telefon");
                });

                foreach (var participant in participants)
                {
                    table.Cell().Element(BodyCell).Text(participant.Sequence.ToString());
                    table.Cell().Element(BodyCell).Text(participant.FullName);
                    table.Cell().Element(BodyCell).Text(participant.NationalId);
                    table.Cell().Element(BodyCell).Text(participant.Phone);
                }
            });
            page.Footer().AlignCenter().Text(text =>
            {
                text.Span("Sayfa ");
                text.CurrentPageNumber();
                text.Span(" / ");
                text.TotalPages();
            });
        })).GeneratePdf(filePath);
    }

    private static void RegisterTurkishFont()
    {
        if (_registeredFontStream is not null)
            return;

        var fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
        if (!File.Exists(fontPath))
            throw new FileNotFoundException("Türkçe karakter desteği için Arial yazı tipi bulunamadı.", fontPath);

        _registeredFontStream = new MemoryStream(File.ReadAllBytes(fontPath));
        QuestPDF.Drawing.FontManager.RegisterFont(_registeredFontStream);
        QuestPDF.Settings.License = LicenseType.Community;
    }

    private static IContainer HeaderCell(IContainer container) =>
        container.Background(Colors.Grey.Lighten3).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(5).DefaultTextStyle(style => style.SemiBold());

    private static IContainer BodyCell(IContainer container) =>
        container.Border(1).BorderColor(Colors.Grey.Lighten2).Padding(5);
}
