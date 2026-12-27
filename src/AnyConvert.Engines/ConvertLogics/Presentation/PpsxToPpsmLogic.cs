using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPSX → PPSM.</summary>
public sealed class PpsxToPpsmLogic : ConversionPairLogicBase
{
    public override string From => "ppsx";
    public override string To => "ppsm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPSX to PPSM";
}
