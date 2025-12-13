using UnityEngine;  
using System.IO; // เราต้องใช้ตัวนี้เพื่อให้ Unity สามารถ "สร้างโฟลเดอร์" และ "เขียนไฟล์ CSV" ลงในคอมพิวเตอร์ได้
using System.Text; //เราใช้ StringBuilder แทนการใช้ String บวกกันปกติ เพราะมันเร็วกว่ามากและไม่กินแรม เมื่อต้องจดข้อมูลรัวๆ ทุกเสี้ยววินาที
using System.Collections.Generic; //Libraries

public class Projectile : MonoBehaviour
{
    [Header("Settings")]
    public GameObject fracturedWallPrefab;
    public float explosionForce = 10f; // เเรงระเบิด
    public float explosionRadius = 5f;
    public float destroyAfter = 15f; // ทำลายตัวเองหลังจากไม่ชนอะไรเลย ภายใน 15 วินาที

    // ตัวแปรเก็บข้อมูล
    private Rigidbody rb;
    private float timeSinceFired = 0f;
    private StringBuilder csvData; 
    
    private static int shotCount = 0; 
    private int currentShotID;

    void Start()
    {
        rb = GetComponent<Rigidbody>(); // ดึง Rigidbody มาเก็บไว้ก่อน ไม่งั้นจะไม่รู้วิธีวัดความเร็ว
        currentShotID = shotCount++; // shotCount++ ทำให้กระสุนนัดแรกชื่อ(csv file) Shot_0, นัดต่อไป Shot_1 ไปเรื่อยๆ ไฟล์จะไม่ทับกัน
        
        csvData = new StringBuilder(); // สมุดจดค่า
        
        // หัวตารางให้มีครบ 3 แกน
        csvData.AppendLine("Time(s),Vel_X,Vel_Y,Vel_Z,Drag_Force(N)"); 

        Destroy(gameObject, destroyAfter); // ตั้งเวลาตาย: ถ้ากระสุนยิงออกไปแล้วไม่ชนอะไรเลย (เช่น ยิงออกนอกโลก) มันจะทำลายตัวเองเมื่อครบเวลา destroyAfter (เพื่อสั่งเซฟไฟล์)
    }

    void FixedUpdate()
    {
        if (rb != null) //ถ้ามีrigidbodyทำงานใน func นี้
        {
            timeSinceFired += Time.fixedDeltaTime; // จับเวลา
            
            Vector3 v = rb.linearVelocity; 

            // [แก้ไขจุดที่ 2] คำนวณแรงต้านอากาศ (F = m * drag * v)
            // แรงต้านจะมีค่ามาก ถ้าความเร็วสูง หรือค่า Drag สูง
            float dragForce = v.magnitude * rb.linearDamping * rb.mass;

            // บันทึกค่า: เวลา, Vel_X, Vel_Y, Vel_Z, และ **Drag_Force**
            csvData.AppendLine($"{timeSinceFired:F4},{v.x:F4},{v.y:F4},{v.z:F4},{dragForce:F4}");
            
            // (แถม) วาดเส้นสีแดงในฉากให้ดูทิศทางแรงต้าน (Debug)
            // แรงต้านจะสวนทางกับความเร็ว (-v)
            Debug.DrawRay(transform.position, -v.normalized * dragForce * 0.5f, Color.red);
        }
    }

    void OnDestroy()
    {
        SaveDataToFile(); // save ทันที ที่ลูกหายหรือไม่เกิดการเคลื่อนที่
    }

    void SaveDataToFile() // ที่ save file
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