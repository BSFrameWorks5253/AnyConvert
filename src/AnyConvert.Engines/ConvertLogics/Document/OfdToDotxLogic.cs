using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OFD → DOTX.</summary>
public sealed class OfdToDotxLogic : ConversionPairLogicBase
{
    public override string From => "ofd";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OFD to DOTX";
}
