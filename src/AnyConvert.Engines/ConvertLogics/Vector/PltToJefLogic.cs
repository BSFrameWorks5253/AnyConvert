using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PLT → JEF.</summary>
public sealed class PltToJefLogic : ConversionPairLogicBase
{
    public override string From => "plt";
    public override string To => "jef";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PLT to JEF";
}
