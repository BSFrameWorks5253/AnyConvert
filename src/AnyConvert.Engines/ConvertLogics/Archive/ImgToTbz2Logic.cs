using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for IMG → TAR.BZ2.</summary>
public sealed class ImgToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "img";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "IMG to TAR.BZ2";
}
