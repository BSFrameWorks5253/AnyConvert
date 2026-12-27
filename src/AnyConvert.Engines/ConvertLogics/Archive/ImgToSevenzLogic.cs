using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for IMG → 7Z.</summary>
public sealed class ImgToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "img";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "IMG to 7Z";
}
