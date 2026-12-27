using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for DocBook → Jupyter.</summary>
public sealed class DbkToIpynbLogic : ConversionPairLogicBase
{
    public override string From => "dbk";
    public override string To => "ipynb";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "DocBook to Jupyter";
}
