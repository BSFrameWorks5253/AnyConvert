using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ALZ → Minecraft world template.</summary>
public sealed class AlzToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "alz";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ALZ to Minecraft world template";
}
