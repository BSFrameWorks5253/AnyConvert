using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for EGG → TAR.BZ2.</summary>
public sealed class EggToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "egg";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "EGG to TAR.BZ2";
}
