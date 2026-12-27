using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPSM → PPT.</summary>
public sealed class PpsmToPptLogic : ConversionPairLogicBase
{
    public override string From => "ppsm";
    public override string To => "ppt";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPSM to PPT";
}
