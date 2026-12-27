using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CAB → Modrinth modpack.</summary>
public sealed class CabToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "cab";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CAB to Modrinth modpack";
}
