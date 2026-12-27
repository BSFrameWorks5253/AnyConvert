using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LHA → Garry's Mod addon (GMA).</summary>
public sealed class LhaToGmaLogic : ConversionPairLogicBase
{
    public override string From => "lha";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LHA to Garry's Mod addon (GMA)";
}
