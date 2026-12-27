using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for FODP → PPT.</summary>
public sealed class FodpToPptLogic : ConversionPairLogicBase
{
    public override string From => "fodp";
    public override string To => "ppt";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "FODP to PPT";
}
