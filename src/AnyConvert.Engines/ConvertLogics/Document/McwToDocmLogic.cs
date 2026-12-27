using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for MacWrite → DOCM.</summary>
public sealed class McwToDocmLogic : ConversionPairLogicBase
{
    public override string From => "mcw";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "MacWrite to DOCM";
}
