using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOTM → FODT.</summary>
public sealed class DotmToFodtLogic : ConversionPairLogicBase
{
    public override string From => "dotm";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOTM to FODT";
}
