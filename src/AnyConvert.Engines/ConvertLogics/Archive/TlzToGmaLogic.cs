using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.LZ → Garry's Mod addon (GMA).</summary>
public sealed class TlzToGmaLogic : ConversionPairLogicBase
{
    public override string From => "tlz";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.LZ to Garry's Mod addon (GMA)";
}
