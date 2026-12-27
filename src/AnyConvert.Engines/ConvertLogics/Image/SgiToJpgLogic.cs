using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → JPG.</summary>
public sealed class SgiToJpgLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to JPG";
}
