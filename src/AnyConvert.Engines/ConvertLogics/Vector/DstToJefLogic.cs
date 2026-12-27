using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for DST → JEF.</summary>
public sealed class DstToJefLogic : ConversionPairLogicBase
{
    public override string From => "dst";
    public override string To => "jef";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "DST to JEF";
}
