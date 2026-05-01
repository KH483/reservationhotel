namespace reservationhotel.Models;

public class ServiceChoisi
{
    public string Nom { get; set; } = string.Empty;
    public string Icone { get; set; } = string.Empty;
    public decimal PrixParNuit { get; set; }
}

public class DetailPrix
{
    public TypeChambre TypeChambre { get; set; }
    public int NombreNuits { get; set; }

    // Base
    public decimal PrixBaseParNuit { get; set; }
    public decimal SousTotalBase => PrixBaseParNuit * NombreNuits;

    // Saison
    public string NomSaison { get; set; } = "Prix normal";
    public decimal CoefficientSaison { get; set; } = 1.0m;
    public decimal ImpactSaison => SousTotalBase * (CoefficientSaison - 1);

    // Services choisis par le client
    public List<ServiceChoisi> ServicesChoisis { get; set; } = new();
    public decimal TotalServicesParNuit => ServicesChoisis.Sum(s => s.PrixParNuit);
    public decimal TotalServices => TotalServicesParNuit * NombreNuits;

    // Sous-total avant réduction
    public decimal SousTotalAvantReduction => (SousTotalBase * CoefficientSaison) + TotalServices;

    // Réduction
    public string DescriptionReduction { get; set; } = string.Empty;
    public decimal PourcentageReduction { get; set; } = 0;
    public decimal MontantReduction => SousTotalAvantReduction * (PourcentageReduction / 100);

    // Prix final
    public decimal PrixFinal => SousTotalAvantReduction - MontantReduction;
    public decimal PrixParNuitFinal => NombreNuits > 0 ? Math.Round(PrixFinal / NombreNuits, 2) : 0;
}
