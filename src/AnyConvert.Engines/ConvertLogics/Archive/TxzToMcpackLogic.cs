using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.XZ → Minecraft pack.</summary>
public sealed class TxzToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "txz";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.XZ to Minecraft pack";
}
