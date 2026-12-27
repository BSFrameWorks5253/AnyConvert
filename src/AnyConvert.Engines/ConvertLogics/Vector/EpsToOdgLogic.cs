using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for EPS → ODG.</summary>
public sealed class EpsToOdgLogic : ConversionPairLogicBase
{
    public override string From => "eps";
    public override string To => "odg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "EPS to ODG";
}
