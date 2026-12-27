using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for DPS → POTX.</summary>
public sealed class DpsToPotxLogic : ConversionPairLogicBase
{
    public override string From => "dps";
    public override string To => "potx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "DPS to POTX";
}
