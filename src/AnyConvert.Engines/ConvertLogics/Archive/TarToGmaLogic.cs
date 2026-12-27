using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR → Garry's Mod addon (GMA).</summary>
public sealed class TarToGmaLogic : ConversionPairLogicBase
{
    public override string From => "tar";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR to Garry's Mod addon (GMA)";
}
