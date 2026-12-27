using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PES → JEF.</summary>
public sealed class PesToJefLogic : ConversionPairLogicBase
{
    public override string From => "pes";
    public override string To => "jef";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PES to JEF";
}
