using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for EGG → ZIP.</summary>
public sealed class EggToZipLogic : ConversionPairLogicBase
{
    public override string From => "egg";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "EGG to ZIP";
}
