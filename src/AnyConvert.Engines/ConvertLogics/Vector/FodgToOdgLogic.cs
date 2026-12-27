using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for FODG → ODG.</summary>
public sealed class FodgToOdgLogic : ConversionPairLogicBase
{
    public override string From => "fodg";
    public override string To => "odg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "FODG to ODG";
}
