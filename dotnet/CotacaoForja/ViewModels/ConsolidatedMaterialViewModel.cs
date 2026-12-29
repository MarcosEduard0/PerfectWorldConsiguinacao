using System.Globalization;
using System.Windows.Media;
using CotacaoForja.Core.Models;
using CotacaoForja.Core.Services;

namespace CotacaoForja.ViewModels;

public sealed class ConsolidatedMaterialViewModel : ViewModelBase
{
    private int _needed;
    private int _owned;
    private int? _missingOverride;
    private bool _isOwnedEditable = true;
    private string _unitPriceText = "—";
    private string _subtotalText = "—";
    private string? _quoteTooltip;
    private readonly Action<string, int> _onOwnedChanged;
    public string MaterialId { get; }
    public string Name { get; }
    public string Tooltip { get; }
    public ImageSource? IconImage { get; }
    public int Needed => _needed;
    public int Missing => _missingOverride ?? Math.Max(0, Needed - Owned);
    public bool IsOwnedEditable => _isOwnedEditable;
    public bool IsOwnedReadOnly => !IsOwnedEditable;
    public string MissingText => Missing == 0 ? "0 (Concluído)" : Missing.ToString("N0", CultureInfo.GetCultureInfo("pt-BR"));
    public bool IsComplete => Missing == 0;
    public string UnitPriceText { get => _unitPriceText; private set => SetProperty(ref _unitPriceText, value); }
    public string SubtotalText { get => _subtotalText; private set => SetProperty(ref _subtotalText, value); }
    public string? QuoteTooltip { get => _quoteTooltip; private set => SetProperty(ref _quoteTooltip, value); }
    public int Owned
    {
        get => _owned;
        set
        {
            if (!IsOwnedEditable) return;
            if (!SetProperty(ref _owned, Math.Clamp(value, 0, 999999))) return;
            RefreshMissing();
            _onOwnedChanged(MaterialId, _owned);
        }
    }
    public ConsolidatedMaterialViewModel(MaterialDefinition definition, ImageSource? image, int owned, Action<string, int> onOwnedChanged)
    {
        MaterialId = definition.Id; Name = definition.Name; IconImage = image; _owned = owned;
        _onOwnedChanged = onOwnedChanged;
        Tooltip = Name + string.Concat((definition.Conversions ?? []).Select(c =>
            $"\nAlternativa: {c.UnitsPerMaterial} × {c.ExpectedOfferName} para 1 unidade."));
    }
    public void SetNeeded(int value)
    {
        _needed = value; OnPropertyChanged(nameof(Needed)); RefreshMissing();
    }
    public void SetInventory(int needed, int owned, int missing, bool editable)
    {
        _needed = needed; _owned = owned; _isOwnedEditable = editable;
        _missingOverride = editable ? null : missing;
        OnPropertyChanged(nameof(Needed)); OnPropertyChanged(nameof(Owned));
        OnPropertyChanged(nameof(IsOwnedEditable)); OnPropertyChanged(nameof(IsOwnedReadOnly)); RefreshMissing();
    }
    private void RefreshMissing()
    {
        OnPropertyChanged(nameof(Missing)); OnPropertyChanged(nameof(MissingText)); OnPropertyChanged(nameof(IsComplete));
    }
    public void ApplyQuote(IEnumerable<MaterialAllocation>? allocations, QuoteMode mode = QuoteMode.TotalSelling)
    {
        var lines = allocations?.Where(a => a.MaterialId == MaterialId).ToArray();
        var culture = CultureInfo.GetCultureInfo("pt-BR");
        if (lines is null || lines.Length == 0)
        {
            UnitPriceText = "—"; SubtotalText = Missing == 0 ? "0" : "—"; QuoteTooltip = Tooltip; return;
        }
        var cost = lines.Sum(a => a.CostCoins);
        var purchased = lines.Sum(a => a.PurchasedUnits);
        UnitPriceText = purchased > 0 ? ((decimal)cost / purchased).ToString("N2", culture) : "—";
        SubtotalText = cost.ToString("N0", culture) + (lines.Any(a => a.UnfulfilledUnits > 0) ? " *" : "");
        QuoteTooltip = (mode == QuoteMode.LowestPrice
            ? $"Simulação por preço fixo; iguala a maior compra válida por item após mediana/MAD dos logaritmos (|z modificado| ≤ {LowestPricePolicy.OutlierCutoff.ToString(culture)}). Sem compras válidas, menor venda. Conversões competem pelo menor custo efetivo. Sem piso de preço. Ignora estoque dos anúncios. Aba usada: " +
                string.Join(", ", lines.Select(a => a.PriceSourceSide).Where(s => s is not null).Distinct()) + "."
            : "Preço unitário médio ponderado das unidades cotadas em Vendendo; respeita estoque e conversões.") +
            string.Concat(lines.SelectMany(a => a.Purchases ?? []).Select(p =>
                $"\n{p.SourceUnitsPurchased} × {p.ItemName} → {p.MaterialUnitsProduced} unid.: {p.CostCoins.ToString("N0", culture)} moedas"));
    }
}
