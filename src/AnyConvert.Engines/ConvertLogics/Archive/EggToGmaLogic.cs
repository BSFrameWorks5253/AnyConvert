using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for EGG → Garry's Mod addon (GMA).</summary>
public sealed class EggToGmaLogic : ConversionPairLogicBase
{
    public override string From => "egg";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "EGG to Garry's Mod addon (GMA)";
}
