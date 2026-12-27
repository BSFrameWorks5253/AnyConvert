using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for ODG → PES.</summary>
public sealed class OdgToPesLogic : ConversionPairLogicBase
{
    public override string From => "odg";
    public override string To => "pes";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "ODG to PES";
}
