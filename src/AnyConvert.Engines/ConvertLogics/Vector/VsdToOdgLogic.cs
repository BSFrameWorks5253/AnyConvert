using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for VSD → ODG.</summary>
public sealed class VsdToOdgLogic : ConversionPairLogicBase
{
    public override string From => "vsd";
    public override string To => "odg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "VSD to ODG";
}
