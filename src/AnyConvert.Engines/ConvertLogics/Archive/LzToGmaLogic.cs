using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZ → Garry's Mod addon (GMA).</summary>
public sealed class LzToGmaLogic : ConversionPairLogicBase
{
    public override string From => "lz";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZ to Garry's Mod addon (GMA)";
}
