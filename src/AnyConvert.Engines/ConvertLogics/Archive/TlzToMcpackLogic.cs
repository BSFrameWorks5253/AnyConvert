using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.LZ → Minecraft pack.</summary>
public sealed class TlzToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "tlz";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.LZ to Minecraft pack";
}
