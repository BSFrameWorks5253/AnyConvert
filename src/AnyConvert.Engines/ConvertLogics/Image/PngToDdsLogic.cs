using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → DDS.</summary>
public sealed class PngToDdsLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to DDS";
}
