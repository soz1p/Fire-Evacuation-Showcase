using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class cshOutdoorCall : MonoBehaviour
{
    public GameObject player;
    public GameObject assetToCall;
    public GameObject celebrationParticles;
    public TMP_Text warningText;
    public Button lobbyButton;
    public Slider healthSlider;
    private bool isAssetCalled = false;
    public static bool isSurvived = false;



    public static List<GameObject> fires = new List<GameObject>();

    // Start is called before the first frame update
    void Awake()
    {
        isSurvived = false;
        fires.Clear();
    }

    void Start()
    {
        lobbyButton.gameObject.SetActive(false);
        celebrationParticles.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (player.transform.position.y <= 31 && !isAssetCalled)
        {
            Vector3 assetToCallPosition = player.transform.position + new Vector3(Random.Range(-100f, 100f), 0f, Random.Range(-100f, 100f));
            RaycastHit ground;
            if (Physics.Raycast(assetToCallPosition + Vector3.up * 200f, Vector3.down,
                out ground, 400f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                assetToCallPosition = ground.point + Vector3.up * 0.5f;
            }
            GameObject newAsset = Instantiate(assetToCall, assetToCallPosition, Quaternion.identity);
            newAsset.tag = "CallBox";
            BoxCollider callCollider = newAsset.GetComponent<BoxCollider>();
            if (callCollider == null) callCollider = newAsset.AddComponent<BoxCollider>();
            callCollider.isTrigger = true;
            Rigidbody callBody = newAsset.GetComponent<Rigidbody>();
            if (callBody == null) callBody = newAsset.AddComponent<Rigidbody>();
            callBody.isKinematic = true;
            callBody.useGravity = false;
            newAsset.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);

            warningText.text = "Call 119";
            StartCoroutine(ClearTextAfterSeconds(5));
            isAssetCalled = true;
        }
    }


    IEnumerator ClearTextAfterSeconds(int seconds)
    {
        yield return new WaitForSeconds(seconds);
        warningText.text = "";
    }

    void OnTriggerEnter(Collider collision)
    {
        if (!isSurvived && collision.CompareTag("CallBox"))
        {
            isSurvived = true;
            StopAllCoroutines();
            warningText.text = "You survived!";
            lobbyButton.gameObject.SetActive(true);
            healthSlider.gameObject.SetActive(false);
            celebrationParticles.SetActive(true);
            isSurvived = true;


            foreach (GameObject fire in fires)
            {
                if (fire != null) fire.SetActive(false);
            }
        }
    }
}
