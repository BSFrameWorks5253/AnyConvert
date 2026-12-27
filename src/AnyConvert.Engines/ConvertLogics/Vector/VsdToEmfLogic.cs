using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for VSD → EMF.</summary>
public sealed class VsdToEmfLogic : ConversionPairLogicBase
{
    public override string From => "vsd";
    public override string To => "emf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "VSD to EMF";
}
