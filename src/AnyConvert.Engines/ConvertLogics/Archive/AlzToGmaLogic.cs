using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ALZ → Garry's Mod addon (GMA).</summary>
public sealed class AlzToGmaLogic : ConversionPairLogicBase
{
    public override string From => "alz";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ALZ to Garry's Mod addon (GMA)";
}
