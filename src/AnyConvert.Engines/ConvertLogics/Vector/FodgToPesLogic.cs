using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for FODG → PES.</summary>
public sealed class FodgToPesLogic : ConversionPairLogicBase
{
    public override string From => "fodg";
    public override string To => "pes";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "FODG to PES";
}
