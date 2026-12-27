using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → WEBP.</summary>
public sealed class DdsToWebpLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to WEBP";
}
