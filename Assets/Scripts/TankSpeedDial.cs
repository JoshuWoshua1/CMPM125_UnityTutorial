using TMPro;
using UnityEngine;

public class TankSpeedDial : MonoBehaviour
{
    public TankeMovement tank;
    public Transform needleTransform;
    public TMP_Text speedLabel;

    [Header("Dial Tuning")]
    public float minAngle = 0f;
    public float maxAngle = 90f;
    public float maxSpeed = 20f;
    public bool showAbsoluteSpeed = true;

    void Update()
    {
        if (tank == null || needleTransform == null || maxSpeed <= 0f)
        {
            return;
        }

        float sourceSpeed = showAbsoluteSpeed ? tank.CurrentSpeedAbs : tank.CurrentForwardSpeed;
        float speed01 = Mathf.Clamp01(sourceSpeed / maxSpeed);
        float needleAngle = Mathf.Lerp(minAngle, maxAngle, speed01);

        needleTransform.localRotation = Quaternion.Euler(0f, 0f, needleAngle);

        if (speedLabel != null)
        {
            speedLabel.text = sourceSpeed.ToString("0.0");
        }
    }
}
