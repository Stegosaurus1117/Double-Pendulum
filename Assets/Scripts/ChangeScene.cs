using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    public GameObject ps;
    public GameObject basePen;
    public GameObject rotPen;

    public Rigidbody rbBase;
    public Rigidbody rbRot;
    public Rigidbody rbBase2;
    public Rigidbody rbRot2;

    public GameObject rod1;
    public GameObject rod2;
    public GameObject rod3;
    public GameObject rod4;
    public GameObject rotator;
    public GameObject rotating;

    private Vector3 rod1Pos;
    private Vector3 rod2Pos;
    private Vector3 rod3Pos;
    private Vector3 rod4Pos;

    private Quaternion rod1Rot;
    private Quaternion rod2Rot;
    private Quaternion rod3Rot;
    private Quaternion rod4Rot;
    private Quaternion rotatingorg;


    private Quaternion originalRot;

    public SliderScript slidescript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public void Start()
    {
        slidescript.Power = 10;
        originalRot = basePen.transform.rotation;

        rod1Pos = rod1.transform.position;
        rod2Pos = rod2.transform.position;
        rod3Pos = rod3.transform.position;
        rod4Pos = rod4.transform.position;

        rod1Rot = rod1.transform.rotation;
        rod2Rot = rod2.transform.rotation;
        rod3Rot = rod3.transform.rotation;
        rod4Rot = rod4.transform.rotation;

        rotatingorg = rotating.transform.rotation;
        
        
    }
    
    void Update()
    {
        if (ps.activeSelf)
        {
            Debug.Log(rotator.transform.rotation);
            rotator.transform.eulerAngles = new Vector3(0, 0, slidescript.Rotation);
            rotating.transform.rotation = rotator.transform.rotation;

        }
    }
    
    public void SwitchTest(int sceneNum)
    {
        SceneManager.LoadScene(sceneNum);
    }

    public void PauseScreen()
    {
        rotator.transform.rotation = originalRot;
        slidescript.rotSlider.value = 0f;
        

        basePen.transform.rotation = originalRot;
        rotPen.transform.rotation = originalRot;
        rbRot.isKinematic = true;
        rbBase.isKinematic = true;
        rbRot2.isKinematic = true;
        rbBase2.isKinematic = true;

        rotating.transform.rotation = rotatingorg;

        rod1.transform.position = rod1Pos;
        rod2.transform.position = rod2Pos;
        rod3.transform.position = rod3Pos;
        rod4.transform.position = rod4Pos;

        rod1.transform.rotation = rod1Rot;
        rod2.transform.rotation = rod2Rot;
        rod3.transform.rotation = rod3Rot;
        rod4.transform.rotation = rod4Rot;
        


        ps.SetActive(!ps.activeSelf);


    }

    public void Unpause()
    {
        ps.SetActive(!ps.activeSelf);
    }

    public void Push()
    {
        rbRot.isKinematic = false;
        rbBase.isKinematic = false;
        rbRot2.isKinematic = false;
        rbBase2.isKinematic = false;
        rbRot.AddForce(new Vector3(slidescript.Power, 0, 0), ForceMode.Impulse);
        rbBase.AddForce(new Vector3(slidescript.Power, 0, 0), ForceMode.Impulse);
        Debug.Log(slidescript.Power);
    }
}
