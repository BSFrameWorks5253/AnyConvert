using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PDB → CBR.</summary>
public sealed class PdbToCbrLogic : ConversionPairLogicBase
{
    public override string From => "pdb";
    public override string To => "cbr";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PDB to CBR";
}
