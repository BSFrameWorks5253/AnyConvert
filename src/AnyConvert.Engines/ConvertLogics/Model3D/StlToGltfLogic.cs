using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for STL → glTF.</summary>
public sealed class StlToGltfLogic : ConversionPairLogicBase
{
    public override string From => "stl";
    public override string To => "gltf";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "STL to glTF";
}
