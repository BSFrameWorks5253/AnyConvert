using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for FODP → POTX.</summary>
public sealed class FodpToPotxLogic : ConversionPairLogicBase
{
    public override string From => "fodp";
    public override string To => "potx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "FODP to POTX";
}
