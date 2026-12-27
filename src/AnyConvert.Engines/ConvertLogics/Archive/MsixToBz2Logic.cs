using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for MSIX / AppX (Windows app package) → BZ2.</summary>
public sealed class MsixToBz2Logic : ConversionPairLogicBase
{
    public override string From => "msix";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "MSIX / AppX (Windows app package) to BZ2";
}
