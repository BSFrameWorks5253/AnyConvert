using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for VSD → JEF.</summary>
public sealed class VsdToJefLogic : ConversionPairLogicBase
{
    public override string From => "vsd";
    public override string To => "jef";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "VSD to JEF";
}
