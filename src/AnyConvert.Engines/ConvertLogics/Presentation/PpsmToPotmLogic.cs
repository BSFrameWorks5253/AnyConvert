using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPSM → POTM.</summary>
public sealed class PpsmToPotmLogic : ConversionPairLogicBase
{
    public override string From => "ppsm";
    public override string To => "potm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPSM to POTM";
}
