using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OpenXPS → EML.</summary>
public sealed class OxpsToEmlLogic : ConversionPairLogicBase
{
    public override string From => "oxps";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OpenXPS to EML";
}
