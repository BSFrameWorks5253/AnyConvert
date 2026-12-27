using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Split Archive → TAR.</summary>
public sealed class SplitToTarLogic : ConversionPairLogicBase
{
    public override string From => "split";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Split Archive to TAR";
}
