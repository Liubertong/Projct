using UnityEngine;
using System.IO;   // จำเป็นสำหรับการเขียนไฟล์
using System.Text; // จำเป็นสำหรับการจัดการข้อความยาวๆ
using System.Collections.Generic;

public class Projectile : MonoBehaviour
{
    [Header("Settings")]
    public GameObject fracturedWallPrefab;
    public float explosionForce = 10f;
    public float explosionRadius = 15f;
    public float destroyAfter = 15f; 

    // ตัวแปรสำหรับเก็บข้อมูล
    private Rigidbody rb;
    private float timeSinceFired = 0f;
    private StringBuilder csvData; 
    
    // ตัวนับจำนวนครั้งที่ยิง (Static จะแชร์กันทุกกระสุน)
    private static int shotCount = 0; 
    private int currentShotID;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        
        currentShotID = shotCount;
        shotCount++; 
        
        
        csvData = new StringBuilder();
        csvData.AppendLine("Time(s),Velocity(m/s)"); // หัวตาราง

        
        Destroy(gameObject, destroyAfter);
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            timeSinceFired += Time.fixedDeltaTime;
            float currentVelocity = rb.linearVelocity.magnitude;

            // *** จดบันทึกข้อมูลในเฟรมนี้ ***
            // รูปแบบ: "เวลา,ความเร็ว"
            csvData.AppendLine($"{timeSinceFired:F4},{currentVelocity:F4}");
        }
    }

    
    void OnDestroy()
    {
        SaveDataToFile();
    }

    void SaveDataToFile()
    {
        // 1. ตั้งชื่อไฟล์ (Shot_0.csv, Shot_1.csv, ...)
        string fileName = $"Shot_{currentShotID}.csv";
        
        // 2. หาที่เก็บไฟล์ (เก็บไว้ในโฟลเดอร์ Assets ของโปรเจกต์ เพื่อให้หาง่าย)
        // หมายเหตุ: ถ้า Build เกมไปเล่นจริง ต้องเปลี่ยน Application.dataPath เป็น Application.persistentDataPath
        string filePath = Path.Combine(Application.dataPath, "ProjectileData"); 

        // สร้างโฟลเดอร์ถ้ายังไม่มี
        if (!Directory.Exists(filePath))
        {
            Directory.CreateDirectory(filePath);
        }

        string fullPath = Path.Combine(filePath, fileName);

        // 3. เขียนไฟล์
        try
        {
            File.WriteAllText(fullPath, csvData.ToString());
            Debug.Log($"<color=green>Data saved to: {fullPath}</color>");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to save file: " + e.Message);
        }
    }

    // ส่วนของการชน (เหมือนเดิม)
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Destructible"))
        {
            CollapseWall(collision);
        }
        else
        {
            // ถ้าชนพื้น ก็ทำลายตัวเอง (ซึ่งจะไปเรียก OnDestroy -> SaveDataToFile)
            Destroy(gameObject);
        }
    }

    void CollapseWall(Collision wallCollision)
    {
        Vector3 wallPosition = wallCollision.transform.position;
        Quaternion wallRotation = wallCollision.transform.rotation;
        Destroy(wallCollision.gameObject);
        
        if (fracturedWallPrefab != null)
        {
            GameObject fracturedWall = Instantiate(fracturedWallPrefab, wallPosition, wallRotation);
            Vector3 impactPoint = wallCollision.contacts[0].point;
            Rigidbody[] rbs = fracturedWall.GetComponentsInChildren<Rigidbody>();
            foreach (Rigidbody rb in rbs)
            {
                rb.AddExplosionForce(explosionForce, impactPoint, explosionRadius);
            }
        }
        Destroy(gameObject);
    }
}