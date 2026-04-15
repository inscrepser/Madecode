using Unity.VisualScripting;
using UnityEditor.Rendering.Universal.ShaderGraph;
using UnityEngine;
using UnityEngine.UIElements;

public class P2_Playerbasic : MonoBehaviour
{
    
    public float Playerspeed = 10f;
    public Rigidbody2D rb;
    public GameObject ObjBullet;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float X = Input.GetAxisRaw("Horizontal"); //가로 속도
        float Y = Input.GetAxisRaw("Vertical"); //세로 속도
        Vector2 vecdir = new Vector2(X,Y); // 변수에 방향 받기
        if(vecdir.sqrMagnitude>=1f)
            vecdir.Normalize();
        vecdir *= Playerspeed;
        rb.linearVelocity = vecdir;
        //transform.position += vecdir.normalized * Playerspeed * Time.deltaTime;
        //Vector3 MousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        //MousePos.z = 0;
        WorldMouse();

        if (Input.GetMouseButtonDown(0))
        {
            BulletSpawn();
        }
    }

    void WorldMouse()
    {
        Vector3 MousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        MousePos.z = 0;
        Vector2 vecdir = MousePos - transform.position;
        if (vecdir.sqrMagnitude >= 1f)
            vecdir.Normalize();

        float Angle = Mathf.Atan2(vecdir.y,vecdir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0,0,Angle - 90f);
    }

    void BulletSpawn()
    {
        Vector3 BulletPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        BulletPos.z = 0;
        Vector2 vecdir = BulletPos - transform.position;
        if (vecdir.sqrMagnitude >= 1f)
            vecdir.Normalize();

        GameObject Objins = Instantiate(ObjBullet);
        Objins.GetComponent<Bullet>().InitData(vecdir);
    }
}
