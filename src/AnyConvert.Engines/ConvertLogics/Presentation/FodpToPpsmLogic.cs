using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for FODP → PPSM.</summary>
public sealed class FodpToPpsmLogic : ConversionPairLogicBase
{
    public override string From => "fodp";
    public override string To => "ppsm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "FODP to PPSM";
}
