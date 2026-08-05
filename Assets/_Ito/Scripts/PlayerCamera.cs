using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [Header("カメラの位置"),SerializeField] Vector3 _offSet;
    [Header("ターゲット"),SerializeField] GameObject _target;
    [Header("遷移時間"), SerializeField] float _smoothTime = 0.2f;
    float _angleY;
    float _currentSpeed;

    void Update()
    {
       transform.position =_target.transform.position + transform.rotation * _offSet;
        RotationCamera();
    }
    
    void RotationCamera()
    {
        _angleY = Mathf.SmoothDampAngle(transform.eulerAngles.y, _target.transform.eulerAngles.y, ref _currentSpeed, _smoothTime);
        transform.rotation = Quaternion.Euler(0, _angleY, 0);
    }
}
