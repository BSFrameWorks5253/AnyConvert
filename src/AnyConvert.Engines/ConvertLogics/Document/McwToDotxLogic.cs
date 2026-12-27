using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for MacWrite → DOTX.</summary>
public sealed class McwToDotxLogic : ConversionPairLogicBase
{
    public override string From => "mcw";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "MacWrite to DOTX";
}
