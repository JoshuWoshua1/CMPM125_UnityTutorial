using System.Collections;
using UnityEngine;

public class CheckpointController : MonoBehaviour
{
    private static readonly int ColorTintId = Shader.PropertyToID("_ColorTint");

    public CheckpointController nextCheckpoint;
    public MeshRenderer leftPole;
    public MeshRenderer rightPole;
    public bool isFirst;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (isFirst)
        {
            leftPole.material.SetColor(ColorTintId, Color.red);
            rightPole.material.SetColor(ColorTintId, Color.red);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        TankeMovement vehicle = other.GetComponentInParent<TankeMovement>();
        if (vehicle != null)
        {
            if (vehicle.targetCheckpoint == this)
            {
                leftPole.material.SetColor(ColorTintId, Color.white);
                rightPole.material.SetColor(ColorTintId, Color.white);
                if (this.isFirst)
                {
                    vehicle.lapCount++;
                }

                if (nextCheckpoint != null)
                {
                    nextCheckpoint.leftPole.material.SetColor(ColorTintId, Color.red);
                    nextCheckpoint.rightPole.material.SetColor(ColorTintId, Color.red);

                    Debug.Log("Checkpoint reached: " + this.name + ", Next: " + nextCheckpoint.name);
                }

                vehicle.targetCheckpoint = nextCheckpoint;
            }
        }
    }
}
