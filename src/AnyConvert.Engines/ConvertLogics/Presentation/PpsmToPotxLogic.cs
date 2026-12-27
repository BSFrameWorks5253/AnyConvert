using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPSM → POTX.</summary>
public sealed class PpsmToPotxLogic : ConversionPairLogicBase
{
    public override string From => "ppsm";
    public override string To => "potx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPSM to POTX";
}
