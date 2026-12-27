using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for FODG → JEF.</summary>
public sealed class FodgToJefLogic : ConversionPairLogicBase
{
    public override string From => "fodg";
    public override string To => "jef";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "FODG to JEF";
}
