using UnityEngine;
using UnityEditor;
using UnityEngine.Events;
using TextureCompressionQuality = UnityEditor.TextureCompressionQuality;

public class TexturePostProcessor : AssetPostprocessor
{
    void OnPreprocessTexture()
    {

        var invalidAssets = !assetPath.StartsWith("Assets/tmp");
        if (invalidAssets)
        {
            Debug.Log($"Ignore asset : {assetPath}");
            return;
        }
        
        TextureImporter textureImporter = assetImporter as TextureImporter;
        textureImporter.mipmapEnabled = false;
        textureImporter.textureType = TextureImporterType.Default;
        textureImporter.wrapMode = TextureWrapMode.Clamp;
        textureImporter.maxTextureSize = 4096;
        textureImporter.textureCompression = TextureImporterCompression.Compressed;

        var rgbFormat = assetPath.Contains("rgb");
        
        var settings = textureImporter.GetPlatformTextureSettings("iOS");
        settings.overridden = true;
        settings.textureCompression = TextureImporterCompression.Compressed;
        
        // ASTC_RGBA_5x5 Bundle file size almost same as ETC_2_RGBA8
        // memory size is 2.6M, ETC2 is 4M
        settings.format = rgbFormat ? TextureImporterFormat.ASTC_RGB_5x5 : TextureImporterFormat.ASTC_RGBA_5x5;
        textureImporter.SetPlatformTextureSettings(settings);
        

        var androidSettings = textureImporter.GetPlatformTextureSettings("Android");
        androidSettings.overridden = true;
        androidSettings.textureCompression = TextureImporterCompression.Compressed;
        androidSettings.format = rgbFormat ? TextureImporterFormat.ETC2_RGB4 : TextureImporterFormat.ETC2_RGBA8;
        textureImporter.SetPlatformTextureSettings(androidSettings);

        Debug.Log($"Import asset : {assetPath}, Set ios texture compression ===>>> ASTC_RGBA_5x5");
    }
}