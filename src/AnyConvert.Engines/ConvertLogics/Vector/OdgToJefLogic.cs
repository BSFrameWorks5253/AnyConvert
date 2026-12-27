using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for ODG → JEF.</summary>
public sealed class OdgToJefLogic : ConversionPairLogicBase
{
    public override string From => "odg";
    public override string To => "jef";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "ODG to JEF";
}
