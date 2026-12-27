using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for FODG → EMF.</summary>
public sealed class FodgToEmfLogic : ConversionPairLogicBase
{
    public override string From => "fodg";
    public override string To => "emf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "FODG to EMF";
}
