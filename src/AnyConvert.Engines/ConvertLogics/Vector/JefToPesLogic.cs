using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for JEF → PES.</summary>
public sealed class JefToPesLogic : ConversionPairLogicBase
{
    public override string From => "jef";
    public override string To => "pes";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "JEF to PES";
}
