using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
[RequireComponent(typeof(Rigidbody))]
public class TrailCoin : MonoBehaviour
{
    [Header("Coin Animation")]
    public float rotationSpeed = 120f;

    [Header("Floating Animation")]
    public float floatSpeed = 3f;
    public float floatHeight = 0.15f;

    [Header("Collection Effects")]
    public ParticleSystem coinSparkle;
    public int sparkleAmount = 25;

    private TrailRound gameManager;
    private bool collected = false;

    private Transform coinModel;
    private Vector3 originalPosition;

    void Awake()
    {
        gameManager = FindAnyObjectByType<TrailRound>();

        // Configure trigger
        SphereCollider coinCollider =
            GetComponent<SphereCollider>();

        coinCollider.isTrigger = true;
        coinCollider.radius = 0.55f;

        // Configure Rigidbody
        Rigidbody rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
        rb.isKinematic = true;

        // Get the visible coin model
        if (transform.childCount > 0)
        {
            coinModel = transform.GetChild(0);
            originalPosition = coinModel.localPosition;
        }
    }

    void Update()
    {
        if (coinModel == null)
            return;

        // Rotate the coin
        coinModel.Rotate(
            Vector3.up,
            rotationSpeed * Time.deltaTime,
            Space.World
        );

        // Float the coin up and down
        float newY = Mathf.Sin(
            Time.time * floatSpeed
        ) * floatHeight;

        coinModel.localPosition =
            originalPosition + Vector3.up * newY;
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected || gameManager == null)
            return;

        if (gameManager.CollectCoin(other.transform))
        {
            collected = true;

            // Play golden sparkle effect
            if (coinSparkle != null)
            {
                coinSparkle.transform.position =
                    coinModel != null
                    ? coinModel.position
                    : transform.position;

                coinSparkle.Emit(sparkleAmount);
            }

            // Hide the collected coin
            gameObject.SetActive(false);
        }
    }

    public void ResetCoin()
    {
        collected = false;

        if (coinModel != null)
        {
            coinModel.localPosition = originalPosition;
        }

        gameObject.SetActive(true);
    }
}
