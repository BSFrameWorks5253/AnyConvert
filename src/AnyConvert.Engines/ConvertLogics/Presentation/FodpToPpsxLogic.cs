using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for FODP → PPSX.</summary>
public sealed class FodpToPpsxLogic : ConversionPairLogicBase
{
    public override string From => "fodp";
    public override string To => "ppsx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "FODP to PPSX";
}
