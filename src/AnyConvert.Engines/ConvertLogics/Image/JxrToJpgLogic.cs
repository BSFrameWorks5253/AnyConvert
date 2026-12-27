using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → JPG.</summary>
public sealed class JxrToJpgLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to JPG";
}
