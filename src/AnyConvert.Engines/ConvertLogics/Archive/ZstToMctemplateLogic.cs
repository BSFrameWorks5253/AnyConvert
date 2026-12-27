using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZST → Minecraft world template.</summary>
public sealed class ZstToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "zst";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZST to Minecraft world template";
}
