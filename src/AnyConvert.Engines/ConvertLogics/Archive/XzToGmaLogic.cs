using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for XZ → Garry's Mod addon (GMA).</summary>
public sealed class XzToGmaLogic : ConversionPairLogicBase
{
    public override string From => "xz";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "XZ to Garry's Mod addon (GMA)";
}
