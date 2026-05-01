using System.Text.Json;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using reservationhotel.Models;

namespace reservationhotel.Services;

public class FacturePdfService
{
    public FacturePdfService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] Generer(Facture facture, Reservation reservation, Chambre chambre, Hotel? hotel, User? user,
        List<ServiceHotel>? servicesChoisis = null)
    {
        // Essayer de désérialiser le détail du prix pour les infos saison/réduction
        DetailPrix? detail = null;
        if (!string.IsNullOrEmpty(reservation.DetailPrixJson))
        {
            try { detail = System.Text.Json.JsonSerializer.Deserialize<DetailPrix>(reservation.DetailPrixJson); }
            catch { detail = null; }
        }

        // Utiliser les services passés en paramètre (rechargés depuis DB) plutôt que le JSON
        var services = servicesChoisis ?? new List<ServiceHotel>();

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                // En-tête
                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("HotelBook").FontSize(24).Bold().FontColor(Colors.Blue.Darken3);
                            c.Item().Text("Systeme de reservation hoteliere")
                                .FontSize(10).FontColor(Colors.Grey.Medium);
                            if (hotel != null)
                                c.Item().PaddingTop(4).Text(hotel.Nom)
                                    .FontSize(11).Bold().FontColor(Colors.Grey.Darken2);
                        });
                        row.ConstantItem(160)
                            .Background(Colors.Blue.Darken3).Padding(12)
                            .AlignMiddle().AlignCenter()
                            .Text("FACTURE").FontSize(18).Bold().FontColor(Colors.White);
                    });
                    col.Item().PaddingTop(6).LineHorizontal(2).LineColor(Colors.Blue.Darken3);
                });

                page.Content().PaddingTop(20).Column(col =>
                {
                    // Bloc facture + client
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(12).Column(c =>
                        {
                            c.Item().Text("Facture").Bold().FontSize(12).FontColor(Colors.Blue.Darken3);
                            c.Item().PaddingTop(6).Table(t =>
                            {
                                t.ColumnsDefinition(cd => { cd.RelativeColumn(); cd.RelativeColumn(); });
                                InfoRow(t, "N° Facture",      $"#{facture.Id}");
                                InfoRow(t, "N° Reservation",  $"#{reservation.Id}");
                                InfoRow(t, "Date emission",   facture.DateEmission.ToString("dd/MM/yyyy"));
                                InfoRow(t, "Statut",          facture.EstPayee ? "Payee" : "En attente");
                            });
                        });

                        row.ConstantItem(16);

                        row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(12).Column(c =>
                        {
                            c.Item().Text("Client").Bold().FontSize(12).FontColor(Colors.Blue.Darken3);
                            c.Item().PaddingTop(6).Table(t =>
                            {
                                t.ColumnsDefinition(cd => { cd.RelativeColumn(); cd.RelativeColumn(); });
                                InfoRow(t, "Nom",       user?.NomComplet ?? "—");
                                InfoRow(t, "Email",     user?.Email ?? "—");
                                InfoRow(t, "Telephone", user?.Telephone ?? "—");
                            });
                        });
                    });

                    // Détails du séjour
                    col.Item().PaddingTop(18).Text("Details du sejour")
                        .Bold().FontSize(13).FontColor(Colors.Blue.Darken3);

                    col.Item().PaddingTop(6).Border(1).BorderColor(Colors.Grey.Lighten2).Table(t =>
                    {
                        t.ColumnsDefinition(cd =>
                        {
                            cd.RelativeColumn(3);
                            cd.RelativeColumn(2);
                            cd.RelativeColumn(2);
                            cd.RelativeColumn(2);
                            cd.RelativeColumn(1);
                        });
                        t.Header(h =>
                        {
                            foreach (var title in new[] { "Hotel / Chambre", "Type", "Arrivee", "Depart", "Nuits" })
                                h.Cell().Background(Colors.Blue.Darken3).Padding(8)
                                    .Text(title).FontColor(Colors.White).Bold().FontSize(10);
                        });
                        t.Cell().Padding(8).Text($"{hotel?.Nom ?? "—"} / N°{chambre.Numero}");
                        t.Cell().Padding(8).Text(chambre.Type.ToString());
                        t.Cell().Padding(8).Text(reservation.DateArrivee.ToString("dd/MM/yyyy"));
                        t.Cell().Padding(8).Text(reservation.DateDepart.ToString("dd/MM/yyyy"));
                        t.Cell().Padding(8).Text(reservation.NombreNuits.ToString());
                    });

                    // Services choisis
                    if (services.Any())
                    {
                        col.Item().PaddingTop(18).Text("Services choisis")
                            .Bold().FontSize(13).FontColor(Colors.Blue.Darken3);

                        col.Item().PaddingTop(6).Border(1).BorderColor(Colors.Grey.Lighten2).Table(t =>
                        {
                            t.ColumnsDefinition(cd =>
                            {
                                cd.RelativeColumn(4);
                                cd.RelativeColumn(2);
                                cd.RelativeColumn(2);
                            });
                            t.Header(h =>
                            {
                                foreach (var title in new[] { "Service", "Prix / nuit", "Total" })
                                    h.Cell().Background(Colors.Blue.Darken2).Padding(8)
                                        .Text(title).FontColor(Colors.White).Bold().FontSize(10);
                            });
                            foreach (var s in services)
                            {
                                t.Cell().Padding(8).Text(s.Nom);
                                t.Cell().Padding(8).Text($"{s.PrixParNuit:F2} DT");
                                t.Cell().Padding(8).Text($"{s.PrixParNuit * reservation.NombreNuits:F2} DT");
                            }
                            // Ligne total services
                            if (services.Count > 1)
                            {
                                t.Cell().Padding(8).Text("Total services").Bold();
                                t.Cell().Padding(8).Text($"{services.Sum(s => s.PrixParNuit):F2} DT").Bold();
                                t.Cell().Padding(8).Text($"{services.Sum(s => s.PrixParNuit) * reservation.NombreNuits:F2} DT").Bold();
                            }
                        });
                    }

                    // Récapitulatif financier
                    col.Item().PaddingTop(18).AlignRight().Width(280)
                        .Border(1).BorderColor(Colors.Grey.Lighten2).Column(c =>
                        {
                            c.Item().Background(Colors.Grey.Lighten4).Padding(10).Table(t =>
                            {
                                t.ColumnsDefinition(cd => { cd.RelativeColumn(); cd.ConstantColumn(120); });

                                if (detail != null)
                                {
                                    FinanceRow(t, "Prix de base / nuit",
                                        $"{detail.PrixBaseParNuit:F2} DT");
                                    FinanceRow(t, $"Saison ({detail.NomSaison})",
                                        $"x {detail.CoefficientSaison:F2}");
                                    FinanceRow(t, $"Sous-total chambre ({reservation.NombreNuits} nuits)",
                                        $"{detail.SousTotalBase * detail.CoefficientSaison:F2} DT");

                                    if (services.Any())
                                        FinanceRow(t, "Total services",
                                            $"{services.Sum(s => s.PrixParNuit) * reservation.NombreNuits:F2} DT");

                                    if (detail.PourcentageReduction > 0)
                                        FinanceRow(t, $"Reduction ({detail.PourcentageReduction}%)",
                                            $"-{detail.MontantReduction:F2} DT");
                                }
                                else
                                {
                                    FinanceRow(t, $"Chambre x {reservation.NombreNuits} nuits",
                                        $"{facture.MontantHT:F2} DT");
                                    if (services.Any())
                                        FinanceRow(t, "Total services",
                                            $"{services.Sum(s => s.PrixParNuit) * reservation.NombreNuits:F2} DT");
                                }

                                FinanceRow(t, "Montant HT",  $"{facture.MontantHT:F2} DT");
                                FinanceRow(t, $"TVA ({facture.TVA * 100:0}%)",
                                    $"{facture.MontantHT * facture.TVA:F2} DT");
                            });

                            c.Item().Background(Colors.Blue.Darken3).Padding(12).Row(r =>
                            {
                                r.RelativeItem().Text("TOTAL TTC")
                                    .Bold().FontColor(Colors.White).FontSize(14);
                                r.ConstantItem(120).AlignRight()
                                    .Text($"{facture.MontantTTC:F2} DT")
                                    .Bold().FontColor(Colors.White).FontSize(14);
                            });
                        });

                    // Observations
                    if (!string.IsNullOrEmpty(reservation.Observations))
                    {
                        col.Item().PaddingTop(18)
                            .Border(1).BorderColor(Colors.Grey.Lighten2).Padding(10).Column(c =>
                            {
                                c.Item().Text("Observations").Bold().FontColor(Colors.Blue.Darken3);
                                c.Item().PaddingTop(4).Text(reservation.Observations)
                                    .FontColor(Colors.Grey.Darken2);
                            });
                    }

                    // Pied de page contenu
                    col.Item().PaddingTop(30).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                    col.Item().PaddingTop(8).AlignCenter()
                        .Text("Merci pour votre confiance. Contact : contact@hotelbook.com")
                        .FontSize(9).FontColor(Colors.Grey.Medium).Italic();
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Page ");
                    x.CurrentPageNumber();
                    x.Span(" / ");
                    x.TotalPages();
                    x.Span($"  —  Genere le {DateTime.Now:dd/MM/yyyy HH:mm}")
                        .FontSize(9).FontColor(Colors.Grey.Medium);
                });
            });
        }).GeneratePdf();
    }

    private static void InfoRow(TableDescriptor t, string label, string value)
    {
        t.Cell().PaddingVertical(3).Text(label).FontColor(Colors.Grey.Darken1).FontSize(10);
        t.Cell().PaddingVertical(3).Text(value).Bold().FontSize(10);
    }

    private static void FinanceRow(TableDescriptor t, string label, string value)
    {
        t.Cell().PaddingVertical(5).PaddingHorizontal(8).Text(label).FontSize(10);
        t.Cell().PaddingVertical(5).PaddingHorizontal(8).AlignRight().Text(value).FontSize(10);
    }
}
