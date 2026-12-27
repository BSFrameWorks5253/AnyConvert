using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for LWP → FODT.</summary>
public sealed class LwpToFodtLogic : ConversionPairLogicBase
{
    public override string From => "lwp";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "LWP to FODT";
}
