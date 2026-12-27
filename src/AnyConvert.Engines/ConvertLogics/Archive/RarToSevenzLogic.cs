using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RAR → 7Z.</summary>
public sealed class RarToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "rar";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RAR to 7Z";
}
