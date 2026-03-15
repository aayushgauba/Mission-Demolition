using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slingshot : MonoBehaviour
{
    [Header("Inscribed")]
    public GameObject projectilePrefab;
    public float velocityMult = 10f;
    [Header("Dynamic")]
    public UnityEngine.Vector3 launchPos;
    public GameObject projectile;
    public bool aimingMode;
    public GameObject launchPoint;
    public GameObject projLinePrefab;
    private Transform leftAnchor;
    private Transform rightAnchor;
    private LineRenderer leftBand;
    private LineRenderer rightBand;
    private AudioSource audioSource;
    private AudioClip snapClip;
    void Awake(){
        Transform launchPointTrans = transform.Find("LaunchPoint");
        launchPoint = launchPointTrans.gameObject;
        launchPoint.SetActive(false);
        launchPos = launchPointTrans.position;
        leftAnchor = transform.Find("Left");
        rightAnchor = transform.Find("Right");
        leftBand = CreateBandRenderer("BandLeft");
        rightBand = CreateBandRenderer("BandRight");
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        snapClip = BuildSnapClip();
        SetBandsToRest();
    }
    void Update(){
        if(!aimingMode) {
            SetBandsToRest();
            return;
        }
        UnityEngine.Vector3 mousePos2D = Input.mousePosition;
        mousePos2D.z = -Camera.main.transform.position.z;
        UnityEngine.Vector3 mousePos3D = Camera.main.ScreenToWorldPoint(mousePos2D);
        UnityEngine.Vector3 mouseDelta = mousePos3D-launchPos;
        float maxMagnitude = this.GetComponent<SphereCollider>().radius;
        if(mouseDelta.magnitude>maxMagnitude){
            mouseDelta.Normalize();
            mouseDelta*=maxMagnitude;
        }
        UnityEngine.Vector3 projPos = launchPos+mouseDelta;
        projectile.transform.position = projPos;
        UpdateBands(projPos);
        if(Input.GetMouseButtonUp(0)){
            aimingMode = false;
            Rigidbody projRB = projectile.GetComponent<Rigidbody>();
            projRB.isKinematic = false;
            projRB.collisionDetectionMode=CollisionDetectionMode.Continuous;
            projRB.velocity = -mouseDelta*velocityMult;
            audioSource.PlayOneShot(snapClip, 0.6f);
            FollowCam.SWITCH_VIEW(FollowCam.eView.slingshot);
            FollowCam.POI = projectile;
            MissionDemolition.SHOT_FIRED();
            Instantiate<GameObject>(projLinePrefab, projectile.transform);
            projectile=null;
            SetBandsToRest();
        }

    }
    void OnMouseEnter(){
        launchPoint.SetActive(true);
    }
    void OnMouseDown(){
        aimingMode = true;
        projectile = Instantiate(projectilePrefab) as GameObject;
        projectile.transform.position = launchPos;
        projectile.GetComponent<Rigidbody>().isKinematic = true;
    }
    void OnMouseExit(){
        launchPoint.SetActive(false);
    }
    private LineRenderer CreateBandRenderer(string bandName) {
        GameObject bandGO = new GameObject(bandName);
        bandGO.transform.SetParent(transform, false);
        LineRenderer lr = bandGO.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.useWorldSpace = true;
        lr.startWidth = 0.12f;
        lr.endWidth = 0.12f;
        lr.numCapVertices = 8;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        Color bandColor = new Color(0.2f, 0.05f, 0.02f, 1f);
        lr.startColor = bandColor;
        lr.endColor = bandColor;
        return lr;
    }
    private void UpdateBands(Vector3 bandEndPos) {
        if (leftAnchor == null || rightAnchor == null || leftBand == null || rightBand == null) {
            return;
        }
        leftBand.SetPosition(0, leftAnchor.position);
        leftBand.SetPosition(1, bandEndPos);
        rightBand.SetPosition(0, rightAnchor.position);
        rightBand.SetPosition(1, bandEndPos);
    }
    private void SetBandsToRest() {
        UpdateBands(launchPos);
    }
    private AudioClip BuildSnapClip() {
        const int sampleRate = 44100;
        const float duration = 0.13f;
        int sampleCount = Mathf.RoundToInt(sampleRate * duration);
        float[] samples = new float[sampleCount];
        for (int i = 0; i < sampleCount; i++) {
            float t = (float)i / sampleRate;
            float envelope = Mathf.Exp(-35f * t);
            float tone = Mathf.Sin(2f * Mathf.PI * 900f * t);
            float noise = Random.Range(-1f, 1f) * 0.25f;
            samples[i] = Mathf.Clamp((tone + noise) * envelope * 0.7f, -1f, 1f);
        }
        AudioClip clip = AudioClip.Create("BandSnap", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
