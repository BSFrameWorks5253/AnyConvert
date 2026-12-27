using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → HEIC.</summary>
public sealed class DdsToHeicLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to HEIC";
}
