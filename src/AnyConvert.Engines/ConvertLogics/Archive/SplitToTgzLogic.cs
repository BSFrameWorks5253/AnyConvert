using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Split Archive → TAR.GZ.</summary>
public sealed class SplitToTgzLogic : ConversionPairLogicBase
{
    public override string From => "split";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Split Archive to TAR.GZ";
}
