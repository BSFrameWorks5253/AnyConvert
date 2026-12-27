using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for CGM → EPS.</summary>
public sealed class CgmToEpsLogic : ConversionPairLogicBase
{
    public override string From => "cgm";
    public override string To => "eps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "CGM to EPS";
}
