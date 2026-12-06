using UnityEditor;
using UnityEngine;

/// <summary>
/// Assets/Resources/UI içindeki resimleri kendiliğinden "Sprite (2D and UI)" olarak içe aktarır
/// (yol haritası, HUD, duraklatma menüsü bunları kullanır). panel.png yuvarlak köşeli 9-slice olur.
/// Menü: Caydirma > Arayuz Resimlerini Hazirla (resimler bu dosyadan ÖNCE kopyalandıysa bir kez çalıştır).
/// </summary>
public class ArayuzResimAyari : AssetPostprocessor
{
    public const string Klasor = "Assets/Resources/UI";

    private void OnPreprocessTexture()
    {
        if (!assetPath.Replace('\\', '/').StartsWith(Klasor + "/")) return;
        Ayarla((TextureImporter)assetImporter);
    }

    private static void Ayarla(TextureImporter ti)
    {
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.wrapMode = TextureWrapMode.Clamp;
        ti.maxTextureSize = 2048;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        if (ti.assetPath.EndsWith("/panel.png")) ti.spriteBorder = new Vector4(34, 34, 34, 34);
    }

    [MenuItem("Caydirma/Arayuz Resimlerini Hazirla")]
    public static void Hazirla()
    {
        if (!AssetDatabase.IsValidFolder(Klasor))
        {
            EditorUtility.DisplayDialog("Arayüz", "Assets/Resources/UI klasörü yok. UI klasörünü Assets/Resources içine kopyala.", "Tamam");
            return;
        }
        int sayi = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Klasor }))
        {
            string yol = AssetDatabase.GUIDToAssetPath(guid);
            if (AssetImporter.GetAtPath(yol) is TextureImporter ti && ti.textureType != TextureImporterType.Sprite)
            {
                Ayarla(ti);
                ti.SaveAndReimport();
                sayi++;
            }
        }
        Debug.Log("ArayuzResimAyari: " + sayi + " resim Sprite yapıldı.");
    }

    public static Sprite Al(string ad) => AssetDatabase.LoadAssetAtPath<Sprite>(Klasor + "/" + ad + ".png");
}
