using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for SNB → PDB.</summary>
public sealed class SnbToPdbLogic : ConversionPairLogicBase
{
    public override string From => "snb";
    public override string To => "pdb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "SNB to PDB";
}
