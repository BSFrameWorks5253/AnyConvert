using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → JPG.</summary>
public sealed class FitsToJpgLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to JPG";
}
