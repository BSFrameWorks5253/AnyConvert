using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.XZ → Minecraft world.</summary>
public sealed class TxzToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "txz";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.XZ to Minecraft world";
}
