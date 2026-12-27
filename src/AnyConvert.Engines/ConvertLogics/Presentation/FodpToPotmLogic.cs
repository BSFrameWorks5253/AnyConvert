using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for FODP → POTM.</summary>
public sealed class FodpToPotmLogic : ConversionPairLogicBase
{
    public override string From => "fodp";
    public override string To => "potm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "FODP to POTM";
}
