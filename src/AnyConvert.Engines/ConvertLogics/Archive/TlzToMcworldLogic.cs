using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.LZ → Minecraft world.</summary>
public sealed class TlzToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "tlz";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.LZ to Minecraft world";
}
