using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for VSD → EPS.</summary>
public sealed class VsdToEpsLogic : ConversionPairLogicBase
{
    public override string From => "vsd";
    public override string To => "eps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "VSD to EPS";
}
