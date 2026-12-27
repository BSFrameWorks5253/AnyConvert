using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPSM → PPSX.</summary>
public sealed class PpsmToPpsxLogic : ConversionPairLogicBase
{
    public override string From => "ppsm";
    public override string To => "ppsx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPSM to PPSX";
}
