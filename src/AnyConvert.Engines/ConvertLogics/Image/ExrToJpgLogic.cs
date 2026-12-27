using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → JPG.</summary>
public sealed class ExrToJpgLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to JPG";
}
