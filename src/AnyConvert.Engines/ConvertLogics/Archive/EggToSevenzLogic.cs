using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for EGG → 7Z.</summary>
public sealed class EggToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "egg";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "EGG to 7Z";
}
