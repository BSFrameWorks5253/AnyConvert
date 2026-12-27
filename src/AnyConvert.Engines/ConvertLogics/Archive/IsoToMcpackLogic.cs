using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ISO → Minecraft pack.</summary>
public sealed class IsoToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "iso";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ISO to Minecraft pack";
}
