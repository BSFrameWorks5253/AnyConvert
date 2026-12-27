using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → JPG.</summary>
public sealed class DdsToJpgLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to JPG";
}
