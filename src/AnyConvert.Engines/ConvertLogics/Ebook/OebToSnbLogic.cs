using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for OEB → SNB.</summary>
public sealed class OebToSnbLogic : ConversionPairLogicBase
{
    public override string From => "oeb";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "OEB to SNB";
}
