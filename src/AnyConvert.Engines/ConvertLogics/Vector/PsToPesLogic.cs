using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PS → PES.</summary>
public sealed class PsToPesLogic : ConversionPairLogicBase
{
    public override string From => "ps";
    public override string To => "pes";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PS to PES";
}
