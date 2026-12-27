using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZMA → Minecraft world template.</summary>
public sealed class LzmaToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "lzma";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZMA to Minecraft world template";
}
