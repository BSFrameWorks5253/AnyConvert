using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for JEF → EPS.</summary>
public sealed class JefToEpsLogic : ConversionPairLogicBase
{
    public override string From => "jef";
    public override string To => "eps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "JEF to EPS";
}
