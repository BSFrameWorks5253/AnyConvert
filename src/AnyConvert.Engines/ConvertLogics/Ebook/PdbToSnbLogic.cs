using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PDB → SNB.</summary>
public sealed class PdbToSnbLogic : ConversionPairLogicBase
{
    public override string From => "pdb";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PDB to SNB";
}
