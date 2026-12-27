using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LIT → PML.</summary>
public sealed class LitToPmlLogic : ConversionPairLogicBase
{
    public override string From => "lit";
    public override string To => "pml";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LIT to PML";
}
