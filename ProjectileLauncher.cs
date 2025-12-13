using UnityEngine;
using UnityEngine.UI; 
using System.Collections;
using TMPro; 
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

    [Header("****Calculation Display****")]
    public TextMeshProUGUI rangeText;

   
    // รายการค่าแรงโน้มถ่วง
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
        if (angleText != null) angleText.text = angle.ToString("F1") + "°"; 
        if (velocity != null) velocity.text = wow.ToString("F1") + " m/s ";

        if (gravityDropdown != null && planetGravities.Count > 0)
        {
            gravityDropdown.value = 0; // update เมื่อเลือก ดาว
            SetGravityFromDropdown(0); // เรียกค่าจาก list ตำเเหน่ง 0
        }
        else if (planetGravities.Count > 0)
        {
            Physics.gravity = planetGravities[0]; // ถ้าไม่เลือกให้ใช้ ตำเเหน่ง list ที่ 0
        }
        
        UpdateRangeText(); // เอาไว้ update ค่า Range_X เอา Function นี้ไปคิดร่วม
    }
    
 
    void Update()
    {
        
        if ( barrelToRotate != null ) 
        {
            barrelToRotate.localRotation = Quaternion.Euler(-angle, 0, 0); // ลบเพราะยิงไปทางซ้าย
        }
        else 
        {
            LauncherPoint.localRotation = Quaternion.Euler(0, 0, angle); // หมุน LauncherPoint ไปที่มุม angle องศา รอบแกน Z เเกน z อยู่ข้างบนชั้นปรับไว้เอง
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
            var _projectile = Instantiate(projectile, launchPoint.position, launchPoint.rotation); // (ลูกปืน,ตำเเหน่งจุดยิง,หมุนจุดยิง)
            _projectile.GetComponent<Rigidbody>().AddForce(wow * launchPoint.right, ForceMode.VelocityChange); // addforce( u * จุดยิง * เปลี่ยนความเร็วของวัตถุนี้ ไปตามค่าที่กำหนด 
            // 'ทันที' โดย 'ไม่สนน้ำหนัก (Mass)' ของวัตถุ )
        }
    }


    
    
    void DrawTrajectory() { if (lineRenderer == null) // วาดเส้นวิถี ถ้าไม่มี lineRenderer ก็จบกลับบ้าน(return)
        {
            return; 
        }

        // 2. ตั้งค่าจำนวนจุดบนเส้น
        lineRenderer.positionCount = linePoints;

        // 3. หาค่าเริ่มต้น
        Vector3 startPosition = launchPoint.position;
        Vector3 startVelocity = wow * launchPoint.right; // ความเร็วเริ่มต้น (ทิศทาง + ความแรง)
        
        // 4. วนลูปเพื่อคำนวณและวาดแต่ละจุด เป็นเส้นต่อๆกันจะสู
        for (int i = 0; i < linePoints; i++)
        {
            // คำนวณเวลา ณ จุดนั้น
            float time = i * timeIntervalInPoints; // ความห่างของช่วงจุดเเต่ละตำเเหน่งในช่วงเวลา
            
            
            Vector3 point = startPosition + startVelocity * time + 0.5f * Physics.gravity * time * time;
            
            // 5. กำหนดตำแหน่งของจุดบนเส้น
            lineRenderer.SetPosition(i, point);
        } }

    void UpdateRangeText()
    {
        if (rangeText == null) return;

        float u = wow; // ความเร็วต้น
        float g = Mathf.Abs(Physics.gravity.y); // แรงโน้มถ่วง (เอาค่าบวก)
        float thetaRad = angle * Mathf.Deg2Rad; // แปลงมุมเป็น Radian

        // คำนวณ
        float range = (u * u * Mathf.Sin(2 * thetaRad)) / g;

        rangeText.text = "Est. Range: " + range.ToString("F2") + " m";
    }

    // **ฟังก์ชันที่ใช้รับค่าจาก UI Slider**
    public void SetAngleFromSlider(float newAngle)
    {
        angle = newAngle;
        
        // อัปเดต Text ทุกครั้งที่ Slider เปลี่ยนค่า
        if (angleText != null)
        {
            angleText.text = angle.ToString("F1") + "°";
        }
        UpdateRangeText();
    }

    public void SetVelocityFromKUY(float NewWow)
    {
        wow = NewWow;
        if (velocity != null)
        {
            velocity.text = wow.ToString("F1") + " m/s ";
        }
        UpdateRangeText();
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
        UpdateRangeText();
    }


    

}