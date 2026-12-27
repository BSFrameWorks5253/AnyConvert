using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for MacWrite → FODT.</summary>
public sealed class McwToFodtLogic : ConversionPairLogicBase
{
    public override string From => "mcw";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "MacWrite to FODT";
}
