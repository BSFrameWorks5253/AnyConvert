using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for WMF → EPS.</summary>
public sealed class WmfToEpsLogic : ConversionPairLogicBase
{
    public override string From => "wmf";
    public override string To => "eps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "WMF to EPS";
}
