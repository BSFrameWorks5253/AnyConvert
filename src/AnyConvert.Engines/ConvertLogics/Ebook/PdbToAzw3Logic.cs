using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PDB → AZW3.</summary>
public sealed class PdbToAzw3Logic : ConversionPairLogicBase
{
    public override string From => "pdb";
    public override string To => "azw3";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PDB to AZW3";
}
