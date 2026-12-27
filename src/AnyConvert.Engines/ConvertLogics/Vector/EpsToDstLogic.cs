using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for EPS → DST.</summary>
public sealed class EpsToDstLogic : ConversionPairLogicBase
{
    public override string From => "eps";
    public override string To => "dst";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "EPS to DST";
}
