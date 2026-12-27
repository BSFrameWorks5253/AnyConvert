using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for FODG → PS.</summary>
public sealed class FodgToPsLogic : ConversionPairLogicBase
{
    public override string From => "fodg";
    public override string To => "ps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "FODG to PS";
}
