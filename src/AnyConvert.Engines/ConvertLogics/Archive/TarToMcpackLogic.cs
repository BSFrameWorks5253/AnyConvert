using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR → Minecraft pack.</summary>
public sealed class TarToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "tar";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR to Minecraft pack";
}
