using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for DPS → PPT.</summary>
public sealed class DpsToPptLogic : ConversionPairLogicBase
{
    public override string From => "dps";
    public override string To => "ppt";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "DPS to PPT";
}
