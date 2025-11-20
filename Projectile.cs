using UnityEngine;
using System.IO;
using System.Text;
using System.Collections.Generic;

public class Projectile : MonoBehaviour
{
    [Header("Settings")]
    public GameObject fracturedWallPrefab;
    public float explosionForce = 10f;
    public float explosionRadius = 5f;
    public float destroyAfter = 15f;

    // ตัวแปรเก็บข้อมูล
    private Rigidbody rb;
    private float timeSinceFired = 0f;
    private StringBuilder csvData; 
    
    private static int shotCount = 0; 
    private int currentShotID;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentShotID = shotCount++;
        
        csvData = new StringBuilder();
        
        // [ส่วนที่แก้ไข 1] เปลี่ยนหัวตารางให้มีครบ 3 แกน
        csvData.AppendLine("Time(s),Vel_X,Vel_Y,Vel_Z"); 

        Destroy(gameObject, destroyAfter);
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            timeSinceFired += Time.fixedDeltaTime;
            
            // [ส่วนที่แก้ไข 2] ดึงค่า Vector3 ออกมาตรงๆ (ไม่ใช้ .magnitude)
            Vector3 v = rb.linearVelocity;

            // บันทึกค่าแยก X, Y, Z
            csvData.AppendLine($"{timeSinceFired:F4},{v.x:F4},{v.y:F4},{v.z:F4}");
        }
    }

    void OnDestroy()
    {
        SaveDataToFile();
    }

    void SaveDataToFile()
    {
        string folderPath = Path.Combine(Application.dataPath, "ProjectileData");
        if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

        string filePath = Path.Combine(folderPath, $"Shot_{currentShotID}.csv");

        try
        {
            File.WriteAllText(filePath, csvData.ToString());
            Debug.Log($"<color=green>Vector Data Saved: {filePath}</color>");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Save Failed: " + e.Message);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Destructible"))
        {
            Vector3 wallPosition = collision.transform.position;
            Quaternion wallRotation = collision.transform.rotation;
            Destroy(collision.gameObject);
            
            if (fracturedWallPrefab != null)
            {
                GameObject fracturedWall = Instantiate(fracturedWallPrefab, wallPosition, wallRotation);
                Rigidbody[] rbs = fracturedWall.GetComponentsInChildren<Rigidbody>();
                if(rbs.Length > 0)
                {
                    Vector3 impactPoint = collision.contacts[0].point;
                    foreach (Rigidbody r in rbs)
                        r.AddExplosionForce(explosionForce, impactPoint, explosionRadius);
                }
            }
            Destroy(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}