using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DEB → Garry's Mod addon (GMA).</summary>
public sealed class DebToGmaLogic : ConversionPairLogicBase
{
    public override string From => "deb";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DEB to Garry's Mod addon (GMA)";
}
