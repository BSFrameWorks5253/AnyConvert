using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CAB → Minecraft pack.</summary>
public sealed class CabToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "cab";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CAB to Minecraft pack";
}
