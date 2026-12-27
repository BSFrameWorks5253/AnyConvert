using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PS → EPS.</summary>
public sealed class PsToEpsLogic : ConversionPairLogicBase
{
    public override string From => "ps";
    public override string To => "eps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PS to EPS";
}
