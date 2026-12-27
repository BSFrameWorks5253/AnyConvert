using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for DPS → POTM.</summary>
public sealed class DpsToPotmLogic : ConversionPairLogicBase
{
    public override string From => "dps";
    public override string To => "potm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "DPS to POTM";
}
