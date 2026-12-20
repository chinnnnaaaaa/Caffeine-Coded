using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerRespawn : MonoBehaviour
{
    public float fallLimit = -5f;

    private Vector3 startingPosition;
    private Quaternion startingRotation;
    private CharacterController controller;

    void Awake()
    {
        controller = GetComponent<CharacterController>();

        startingPosition = transform.position;
        startingRotation = transform.rotation;
    }

    void Update()
    {
        if (transform.position.y < fallLimit)
        {
            Respawn();
        }
    }

    public void Respawn()
    {
        controller.enabled = false;

        transform.position = startingPosition + Vector3.up;
        transform.rotation = startingRotation;

        controller.enabled = true;
    }
}