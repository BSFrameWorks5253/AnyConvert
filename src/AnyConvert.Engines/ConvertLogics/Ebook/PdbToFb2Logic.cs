using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PDB → FB2.</summary>
public sealed class PdbToFb2Logic : ConversionPairLogicBase
{
    public override string From => "pdb";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PDB to FB2";
}
