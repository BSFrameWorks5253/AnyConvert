using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for IMG → Garry's Mod addon (GMA).</summary>
public sealed class ImgToGmaLogic : ConversionPairLogicBase
{
    public override string From => "img";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "IMG to Garry's Mod addon (GMA)";
}
