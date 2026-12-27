using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for EGG → Modrinth modpack.</summary>
public sealed class EggToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "egg";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "EGG to Modrinth modpack";
}
