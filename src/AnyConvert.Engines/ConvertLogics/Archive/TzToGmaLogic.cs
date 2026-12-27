using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.Z → Garry's Mod addon (GMA).</summary>
public sealed class TzToGmaLogic : ConversionPairLogicBase
{
    public override string From => "tz";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.Z to Garry's Mod addon (GMA)";
}
