using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ISO → Garry's Mod addon (GMA).</summary>
public sealed class IsoToGmaLogic : ConversionPairLogicBase
{
    public override string From => "iso";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ISO to Garry's Mod addon (GMA)";
}
