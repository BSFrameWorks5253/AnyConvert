using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CAB → Minecraft world template.</summary>
public sealed class CabToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "cab";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CAB to Minecraft world template";
}
