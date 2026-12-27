using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for DST → EPS.</summary>
public sealed class DstToEpsLogic : ConversionPairLogicBase
{
    public override string From => "dst";
    public override string To => "eps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "DST to EPS";
}
