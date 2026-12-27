using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PLT → EPS.</summary>
public sealed class PltToEpsLogic : ConversionPairLogicBase
{
    public override string From => "plt";
    public override string To => "eps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PLT to EPS";
}
