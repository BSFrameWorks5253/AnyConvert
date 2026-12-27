using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZ → Minecraft pack.</summary>
public sealed class LzToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "lz";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZ to Minecraft pack";
}
