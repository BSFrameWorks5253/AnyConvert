using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZXP (Adobe extension) → Minecraft pack.</summary>
public sealed class ZxpToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "zxp";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZXP (Adobe extension) to Minecraft pack";
}
