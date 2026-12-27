using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for GZ → Minecraft world template.</summary>
public sealed class GzToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "gz";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "GZ to Minecraft world template";
}
