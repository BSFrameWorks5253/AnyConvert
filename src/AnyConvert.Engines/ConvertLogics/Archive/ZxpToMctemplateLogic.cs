using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZXP (Adobe extension) → Minecraft world template.</summary>
public sealed class ZxpToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "zxp";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZXP (Adobe extension) to Minecraft world template";
}
