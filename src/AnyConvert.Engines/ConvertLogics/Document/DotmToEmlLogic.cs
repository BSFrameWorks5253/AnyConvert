using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOTM → EML.</summary>
public sealed class DotmToEmlLogic : ConversionPairLogicBase
{
    public override string From => "dotm";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOTM to EML";
}
