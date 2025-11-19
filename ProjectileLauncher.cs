using UnityEngine;
using UnityEngine.UI; // **สำคัญ: ต้องเพิ่ม namespace นี้**
using System.Collections;
using TMPro; // สำหรับ TextMeshPro
using System.Collections.Generic;
using System.IO;
using System.Text;
 
public class ProjectileLauncher : MonoBehaviour
{
    public Transform launchPoint;
    public GameObject projectile;
    public float launchSpeed = 10f;

    [Header("****Barrel Angle Control****")]
    [Range(0f, 90f)] 
    public float angle = 45f; 
    public TextMeshProUGUI angleText;
    public Transform barrelToRotate;
    public Transform LauncherPoint;
    
    [Header("****Trajectory Display****")]
    public LineRenderer lineRenderer;
    public int linePoints = 175;
    public float timeIntervalInPoints = 0.01f;

    [Header("****Velocity Display****")]
    [Range(0f, 100f)]
    public float wow;
    public Slider KUY;
    public TextMeshProUGUI velocity;

    [Header("****Gravity Control****")]
    public TMP_Dropdown gravityDropdown; // ตัวแปรสำหรับ Dropdown

   
    
    // รายการค่าแรงโน้มถ่วง (ต้องเรียงลำดับให้ตรงกับ Dropdown)
    public List<Vector3> planetGravities = new List<Vector3>
    {
        new Vector3(0, -9.81f, 0),  // 0: โลก (Earth)
        new Vector3(0, -1.62f, 0),  // 1: ดวงจันทร์ (Moon)
        new Vector3(0, -3.71f, 0),   // 2: ดาวอังคาร (Mars)
        new Vector3(0, -3.70f, 0),  // 3: ดาวพุธ (Mercury)
        new Vector3(0, -8.87f, 0),  // 4: ดาวศุกร์ (Venus)
        new Vector3(0, -24.79f, 0), // 5: ดาวพฤหัสบดี (Jupiter)
        new Vector3(0, -10.44f, 0), // 6: ดาวเสาร์ (Saturn)
        new Vector3(0, -8.69f, 0),  // 7: ดาวยูเรนัส (Uranus)
        new Vector3(0, -11.15f, 0), // 8: ดาวเนปจูน (Neptune)
        new Vector3(0, -0.62f, 0) // 9: พลูโต (Pluto)

    };

    void Start()
    {

        // ตั้งค่า Text ตอนเริ่มเกมเป็นค่า angle เริ่มต้น
        if (angleText != null)
        {
            // "F1" คือทศนิยม 1 ตำแหน่ง, "F2" คือ 2 ตำแหน่ง
            angleText.text = angle.ToString("F1") + "°"; 
        }

        if (velocity != null)
        {
            velocity.text = wow.ToString("F1") + " m/s ";
        }

        if (gravityDropdown != null && planetGravities.Count > 0)
        {
            gravityDropdown.value = 0; // ตั้งให้ Dropdown เลือกอันแรก (โลก)
            SetGravityFromDropdown(0); // เรียกใช้ฟังก์ชันเพื่อตั้งค่า Gravity
        }
        else if (planetGravities.Count > 0)
        {
            Physics.gravity = planetGravities[0]; // ถ้าลืมลาก Dropdown ก็ให้ใช้ค่าแรกไปก่อน
        }
    }
    
 
    void Update()
    {
        
        if ( barrelToRotate != null ) 
        {
            barrelToRotate.localRotation = Quaternion.Euler(-angle, 0, 0);
        }
        else 
        {
            LauncherPoint.localRotation = Quaternion.Euler(0, 0, angle);
        }
        
        if(lineRenderer != null)
        {
            if(Input.GetMouseButton(0))
            {
                DrawTrajectory();
                lineRenderer.enabled = true;
            }
            else
                lineRenderer.enabled = false;
        }
        
        if (Input.GetMouseButtonDown(1))
        {
            var _projectile = Instantiate(projectile, launchPoint.position, launchPoint.rotation);
            _projectile.GetComponent<Rigidbody>().AddForce(wow * launchPoint.right, ForceMode.VelocityChange);
        }
    }


    
    
    void DrawTrajectory() { if (lineRenderer == null)
        {
            return; 
        }

        // 2. ตั้งค่าจำนวนจุดบนเส้น
        lineRenderer.positionCount = linePoints;

        // 3. หาค่าเริ่มต้น
        Vector3 startPosition = launchPoint.position;
        Vector3 startVelocity = wow * launchPoint.right; // ความเร็วเริ่มต้น (ทิศทาง + ความแรง)
        
        // 4. วนลูปเพื่อคำนวณและวาดแต่ละจุด
        for (int i = 0; i < linePoints; i++)
        {
            // คำนวณเวลา ณ จุดนั้น
            float time = i * timeIntervalInPoints;
            
            
            Vector3 point = startPosition + startVelocity * time + 0.5f * Physics.gravity * time * time;
            
            // 5. กำหนดตำแหน่งของจุดบนเส้น
            lineRenderer.SetPosition(i, point);
        } }
    
    // **ฟังก์ชันที่ใช้รับค่าจาก UI Slider**
    public void SetAngleFromSlider(float newAngle)
    {
        angle = newAngle;
        
        // อัปเดต Text ทุกครั้งที่ Slider เปลี่ยนค่า
        if (angleText != null)
        {
            angleText.text = angle.ToString("F1") + "°";
        }
    }

    public void SetVelocityFromKUY(float NewWow)
    {
        wow = NewWow;
        if (velocity != null)
        {
            velocity.text = wow.ToString("F1") + " m/s ";
        }
    }

    public void SetGravityFromDropdown(int index)
    {
        // ตรวจสอบว่า index อยู่ในขอบเขตของ List ที่เราสร้างไว้หรือไม่
        if (index >= 0 && index < planetGravities.Count)
        {
            // ตั้งค่าแรงโน้มถ่วงกลางของเกม
            Physics.gravity = planetGravities[index];
            Debug.Log("Gravity changed to: " + Physics.gravity.y);
        }
    }
    

}