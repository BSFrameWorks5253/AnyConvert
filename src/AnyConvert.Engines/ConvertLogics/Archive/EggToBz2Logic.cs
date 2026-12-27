using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for EGG → BZ2.</summary>
public sealed class EggToBz2Logic : ConversionPairLogicBase
{
    public override string From => "egg";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "EGG to BZ2";
}
