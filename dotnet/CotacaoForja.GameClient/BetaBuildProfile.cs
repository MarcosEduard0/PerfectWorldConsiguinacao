namespace CotacaoForja.GameClient;

/// <summary>
/// Perfil de offsets validado para o beta de 24/12/2026 e para o
/// <c>elementclient_64.exe</c> aberto em 25/12/2026. Os hashes de arquivo
/// diferem; as RVAs só valem para estas duas amostras já conferidas.
/// Não reutilizar em builds com SHA-256 diferente.
/// </summary>
public static class BetaBuildProfile
{
    public const string ProcessName = "elementclient_64_beta";
    public const string ExpectedSha256 = "64aa608360362ec6db58d03fb35c4ef78ced4d61b4c11c5a046d17ba55373558";
    public const string NormalClientSha256 = "1d94b83f312f6c32386e0006d183534d3a687bdc80734d1513c15fef639cd795";

    public static bool IsSupportedSha256(string? sha256) =>
        string.Equals(sha256, ExpectedSha256, StringComparison.OrdinalIgnoreCase) ||
        string.Equals(sha256, NormalClientSha256, StringComparison.OrdinalIgnoreCase);

    // Cadeia de identidade do personagem e UI.
    public const ulong GamePtrRva = 0x1BECD78;
    public const ulong GameToRunOffset = 0x38;
    public const ulong RunToUiStateOffset = 0x30;
    public const ulong UiStateToUiOffset = 0x10;
    public const ulong RunToHostOffset = 0x78;
    public const ulong HostVTableRva = 0x156E440;
    public const ulong HostPlayerIdOffset = 0x948;
    public const ulong HostNamePtrOffset = 0xD48;
    // Ghidra: FUN_1405f9a30 / leaf 1405f99f0 / FUN_140c038f0 / FUN_140c023d0.
    public const ulong HostShopManagerOffset = 0x32C8;
    public const ulong ShopPageIndexOffset = 0x3D4;
    public const ulong ShopPageCountOffset = 0x3E0;

    // Tabela de diálogos (key+0x08, value+0x10): resultados (Win_ShopItemList) e lista inicial (Win_ShopList).
    public const ulong UiDialogTableOffset = 0x3F0;
    public const int DialogTableKeyOffset = 0x08;
    public const int DialogTableValueOffset = 0x10;
    public const string ShopDialogName = "Win_ShopItemList";
    public const ulong ShopDialogVTableRva = 0x14A2E18;
    public const string ShopListDialogName = "Win_ShopList";
    public const ulong ShopListDialogVTableRva = 0x14A3690;
    // Menu observado no cliente normal em 27/12; tipo/nome/pai/visibilidade validados em runtime.
    public static readonly string[] MainMenuDialogNames = ["Win_Main4", "Win_Main4b"];
    public const ulong MainMenuDialogVTableRva = 0x14DFCD8;
    // RTTI CDlgSystem no hash normal: evidencias/menu-funcao/rtti.json.
    public static readonly string[] FunctionMenuRootNames = ["Win_Main", "Win_Mainb"];
    public const ulong FunctionMenuRootVTableRva = 0x14DF6A8;
    public const string ExpandFunctionMenuButton = "Btn_Function";
    public const ulong StillImageButtonVTableRva = 0x1656320;
    public const ulong DialogNamePtrOffset = 0x80;
    public const string OpenConsignmentButton = "Btn_OfflineShop";
    public const string BackToShopListButton = "Btn_Back";

    // Campos do diálogo.
    public const ulong DialogVisibleOffset = 0xD8;
    public const ulong DialogPosXOffset = 0xE0;
    public const ulong DialogPosYOffset = 0xE4;
    public const ulong DialogControlTableOffset = 0x288;

    // Tabela de controles (key+0x10, value+0x08) e campos de controle.
    public const int ControlTableKeyOffset = 0x10;
    public const int ControlTableValueOffset = 0x08;
    public const ulong ControlParentOffset = 0x18;
    public const ulong ControlNamePtrOffset = 0x28;
    public const ulong ControlEnabledOffset = 0xA8;
    public const ulong ControlXOffset = 0xB4;
    public const ulong ControlYOffset = 0xB8;
    public const ulong ControlWidthOffset = 0xBC;
    public const ulong ControlHeightOffset = 0xC0;
    public const ulong ControlTextPtrOffset = 0xE8;
    public const ulong RadioCheckedOffset = 0x1A9;

    // Nomes dos controles permitidos.
    public const string SearchEdit = "Edt_Search";
    public const string SearchButton = "Btn_Search";
    public const string SellRadio = "Rdo_Sell";
    public const string BuyRadio = "Rdo_Buy";
    public const string ActionButton = "Btn_1";
    public const string PreviousPageButton = "Btn_PageUp";
    public const string NextPageButton = "Btn_PageDown";
    public const int SlotsPerPage = 20;
}
