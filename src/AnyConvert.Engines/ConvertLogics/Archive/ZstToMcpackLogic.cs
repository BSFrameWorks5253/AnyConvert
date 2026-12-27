using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZST → Minecraft pack.</summary>
public sealed class ZstToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "zst";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZST to Minecraft pack";
}
