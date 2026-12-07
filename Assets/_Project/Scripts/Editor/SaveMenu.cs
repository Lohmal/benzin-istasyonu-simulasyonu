using UnityEditor;
using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>Test için kayıt menüsü: kaydı silip oyuna sıfırdan başlamak.</summary>
    static class SaveMenu
    {
        [MenuItem("Benzin İstasyonu/Kaydı Sil (sıfırdan başla)")]
        static void DeleteSave()
        {
            PlayerPrefs.DeleteAll();
            Debug.Log("Kayıt silindi: coin, açılan alanlar ve personel sıfırlandı.");
        }

        [MenuItem("Benzin İstasyonu/Tüm Alanları Aç (test)")]
        static void UnlockAll()
        {
            foreach (PurchasePad pad in Object.FindObjectsByType<PurchasePad>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                PlayerPrefs.SetInt("bi_satin_" + new SerializedObject(pad).FindProperty("id").stringValue, 1);
            PlayerPrefs.Save();
            Debug.Log("Bütün satın alma kutucukları alınmış sayıldı.");
        }
    }
}
