using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for EPS → WMF.</summary>
public sealed class EpsToWmfLogic : ConversionPairLogicBase
{
    public override string From => "eps";
    public override string To => "wmf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "EPS to WMF";
}
