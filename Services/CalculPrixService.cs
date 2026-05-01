using reservationhotel.Models;

namespace reservationhotel.Services;

public class CalculPrixService
{
    private readonly PrixChambreService _prixChambres;
    private readonly SaisonService _saisons;
    private readonly RegleReductionService _reductions;
    private readonly ServiceClientService _servicesClient;

    public CalculPrixService(PrixChambreService prixChambres, SaisonService saisons,
        RegleReductionService reductions, ServiceClientService servicesClient)
    {
        _prixChambres  = prixChambres;
        _saisons       = saisons;
        _reductions    = reductions;
        _servicesClient = servicesClient;
    }

    /// <summary>
    /// Calcule le prix avec les services globaux sélectionnés par le client (IDs de ServicesClient).
    /// </summary>
    public DetailPrix Calculer(TypeChambre typeChambre, DateTime arrivee, DateTime depart,
        List<int> serviceIds, int hotelId = 0)
    {
        int nuits = (depart - arrivee).Days;
        if (nuits <= 0) nuits = 1;

        var detail = new DetailPrix
        {
            TypeChambre = typeChambre,
            NombreNuits = nuits
        };

        // 1. Prix de base selon type de chambre
        detail.PrixBaseParNuit = _prixChambres.ObtenirPrixBase(typeChambre);

        // 2. Coefficient saisonnier
        detail.CoefficientSaison = _saisons.ObtenirCoefficientMoyen(arrivee, depart);
        var saisonActive = _saisons.ObtenirToutes().FirstOrDefault(s => s.EstActive(arrivee));
        detail.NomSaison = saisonActive?.Nom ?? "Prix normal";

        // 3. Services globaux sélectionnés (communs à tous les hôtels)
        if (serviceIds.Any())
        {
            var selectionnes = _servicesClient.ObtenirParIds(serviceIds);
            detail.ServicesChoisis = selectionnes
                .Select(s => new ServiceChoisi { Nom = s.Nom, Icone = s.Icone, PrixParNuit = s.PrixParNuit })
                .ToList();
        }

        // 4. Réduction selon durée
        var regle = _reductions.ObtenirMeilleureReduction(nuits);
        if (regle != null)
        {
            detail.PourcentageReduction = regle.PourcentageReduction;
            detail.DescriptionReduction = regle.Description;
        }

        return detail;
    }
}
