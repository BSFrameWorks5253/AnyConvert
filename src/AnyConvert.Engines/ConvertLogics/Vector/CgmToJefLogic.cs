using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for CGM → JEF.</summary>
public sealed class CgmToJefLogic : ConversionPairLogicBase
{
    public override string From => "cgm";
    public override string To => "jef";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "CGM to JEF";
}
