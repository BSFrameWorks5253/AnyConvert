using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for ODG → EPS.</summary>
public sealed class OdgToEpsLogic : ConversionPairLogicBase
{
    public override string From => "odg";
    public override string To => "eps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "ODG to EPS";
}
