using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for DST → ODG.</summary>
public sealed class DstToOdgLogic : ConversionPairLogicBase
{
    public override string From => "dst";
    public override string To => "odg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "DST to ODG";
}
