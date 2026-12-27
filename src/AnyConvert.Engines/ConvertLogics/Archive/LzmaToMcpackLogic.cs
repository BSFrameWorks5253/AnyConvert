using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZMA → Minecraft pack.</summary>
public sealed class LzmaToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "lzma";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZMA to Minecraft pack";
}
