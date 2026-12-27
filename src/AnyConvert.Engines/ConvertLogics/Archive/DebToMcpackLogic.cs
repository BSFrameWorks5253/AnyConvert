using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DEB → Minecraft pack.</summary>
public sealed class DebToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "deb";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DEB to Minecraft pack";
}
