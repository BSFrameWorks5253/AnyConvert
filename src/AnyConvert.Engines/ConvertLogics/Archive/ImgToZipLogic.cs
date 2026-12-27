using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for IMG → ZIP.</summary>
public sealed class ImgToZipLogic : ConversionPairLogicBase
{
    public override string From => "img";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "IMG to ZIP";
}
