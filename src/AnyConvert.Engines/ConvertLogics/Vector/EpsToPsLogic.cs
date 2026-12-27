using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for EPS → PS.</summary>
public sealed class EpsToPsLogic : ConversionPairLogicBase
{
    public override string From => "eps";
    public override string To => "ps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "EPS to PS";
}
