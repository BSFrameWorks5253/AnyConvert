using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for EPS → PES.</summary>
public sealed class EpsToPesLogic : ConversionPairLogicBase
{
    public override string From => "eps";
    public override string To => "pes";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "EPS to PES";
}
