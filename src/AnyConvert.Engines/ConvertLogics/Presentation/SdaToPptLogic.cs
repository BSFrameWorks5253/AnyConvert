using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for SDA → PPT.</summary>
public sealed class SdaToPptLogic : ConversionPairLogicBase
{
    public override string From => "sda";
    public override string To => "ppt";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "SDA to PPT";
}
