using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → JPG.</summary>
public sealed class PpmToJpgLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to JPG";
}
