using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OFD → DOTM.</summary>
public sealed class OfdToDotmLogic : ConversionPairLogicBase
{
    public override string From => "ofd";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OFD to DOTM";
}
