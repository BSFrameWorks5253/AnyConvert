using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Z → Garry's Mod addon (GMA).</summary>
public sealed class ZToGmaLogic : ConversionPairLogicBase
{
    public override string From => "z";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Z to Garry's Mod addon (GMA)";
}
