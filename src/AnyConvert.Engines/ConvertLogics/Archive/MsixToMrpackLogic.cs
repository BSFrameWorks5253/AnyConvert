using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for MSIX / AppX (Windows app package) → Modrinth modpack.</summary>
public sealed class MsixToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "msix";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "MSIX / AppX (Windows app package) to Modrinth modpack";
}
