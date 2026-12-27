using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.GZ → Minecraft pack.</summary>
public sealed class TgzToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "tgz";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.GZ to Minecraft pack";
}
