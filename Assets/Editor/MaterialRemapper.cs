using UnityEditor;

namespace Project
{
  public class MaterialRemapper : AssetPostprocessor
  {
    void OnPreprocessModel()
    {
      var modelImporter = (ModelImporter)assetImporter;
      modelImporter.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
      modelImporter.materialSearch = ModelImporterMaterialSearch.Local;
      modelImporter.materialLocation = ModelImporterMaterialLocation.InPrefab;
      modelImporter.SearchAndRemapMaterials(ModelImporterMaterialName.BasedOnMaterialName, ModelImporterMaterialSearch.Everywhere);
    }
  }
}
