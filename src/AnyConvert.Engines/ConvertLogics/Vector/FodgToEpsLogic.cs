using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for FODG → EPS.</summary>
public sealed class FodgToEpsLogic : ConversionPairLogicBase
{
    public override string From => "fodg";
    public override string To => "eps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "FODG to EPS";
}
