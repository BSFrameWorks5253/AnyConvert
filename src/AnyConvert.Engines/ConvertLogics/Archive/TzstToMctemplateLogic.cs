using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.ZST → Minecraft world template.</summary>
public sealed class TzstToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "tzst";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.ZST to Minecraft world template";
}
