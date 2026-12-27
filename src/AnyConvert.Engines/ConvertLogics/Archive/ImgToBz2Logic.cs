using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for IMG → BZ2.</summary>
public sealed class ImgToBz2Logic : ConversionPairLogicBase
{
    public override string From => "img";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "IMG to BZ2";
}
