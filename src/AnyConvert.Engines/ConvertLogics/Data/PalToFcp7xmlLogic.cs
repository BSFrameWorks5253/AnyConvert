using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PAL (color palette) → Final Cut Pro 7 XML (Premiere).</summary>
public sealed class PalToFcp7xmlLogic : ConversionPairLogicBase
{
    public override string From => "pal";
    public override string To => "fcp7xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PAL (color palette) to Final Cut Pro 7 XML (Premiere)";
}
