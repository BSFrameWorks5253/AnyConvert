using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RAR → XZ.</summary>
public sealed class RarToXzLogic : ConversionPairLogicBase
{
    public override string From => "rar";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RAR to XZ";
}
