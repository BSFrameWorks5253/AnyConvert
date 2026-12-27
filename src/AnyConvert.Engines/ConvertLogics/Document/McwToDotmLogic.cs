using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for MacWrite → DOTM.</summary>
public sealed class McwToDotmLogic : ConversionPairLogicBase
{
    public override string From => "mcw";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "MacWrite to DOTM";
}
