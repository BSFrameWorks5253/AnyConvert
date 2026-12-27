using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOTX → EML.</summary>
public sealed class DotxToEmlLogic : ConversionPairLogicBase
{
    public override string From => "dotx";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOTX to EML";
}
