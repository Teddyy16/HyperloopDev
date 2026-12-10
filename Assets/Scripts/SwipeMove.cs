using UnityEngine;
using UnityEngine.InputSystem;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using Finger = UnityEngine.InputSystem.EnhancedTouch.Finger;
using UnityEngine.InputSystem.EnhancedTouch;


class Zoom
{
    public float lastDistance;
    public Finger finger1;
    public Finger finger2;

    private float _currentZoomDelta;
    public float ZoomDelta => _currentZoomDelta;

    public float CurrentDistance => Vector2.Distance(finger1.screenPosition, finger2.screenPosition);
    
    public void Calculate()
    {
        //store in variable to reduce number of calculations
        float current = CurrentDistance;
        float delta = lastDistance - current;
        lastDistance = current;
        _currentZoomDelta = delta;
    }

    public Zoom(Finger finger1, Finger finger2)
    {
        lastDistance = Vector2.Distance(finger1.screenPosition, finger2.screenPosition);
        this.finger1 = finger1;
        this.finger2 = finger2;
    }

    public override string ToString()
    {
        return $"{finger1}, {finger2}, {_currentZoomDelta}";
    }
}

public class SwipeMove : MonoBehaviour
{
    private Finger _cameraFinger;
    private Zoom _currentZoom = null;

    [SerializeField, Tooltip("How many unity-units the object moves per pixel swiped.")] private float _moveSensitivity = 0.01f;
    [SerializeField, Tooltip("How many unity-units the object moves per pixel zoomed.")] private float _zoomSensitivity = 0.1f;
    [SerializeField, Tooltip("How far (px) a swipe has to be to be considered valid input.")] private float _swipeThreshold = 10f;

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
        Touch.onFingerUp += OnFingerUp;
        Touch.onFingerDown += OnFingerDown;
    }

    void OnDisable()
    {
        Touch.onFingerUp -= OnFingerUp;
        Touch.onFingerDown -= OnFingerDown;
        EnhancedTouchSupport.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        print(_currentZoom);
        ManageZoom();

        if(_cameraFinger != null && _cameraFinger.isActive && _currentZoom == null)
        {
            Touch touch = _cameraFinger.currentTouch;
            
            float swipeLenght = Vector2.Distance(touch.startScreenPosition, touch.screenPosition);

            if(swipeLenght < _swipeThreshold) return;

            Vector2 swipeDelta = _cameraFinger.currentTouch.delta;

            transform.Translate(new Vector3(-swipeDelta.x, 0, -swipeDelta.y)*_moveSensitivity);
        }
    }

    void ManageZoom()
    {
        if(_currentZoom == null && Touch.activeFingers.Count == 2)
        {
            _currentZoom = new Zoom(Touch.activeFingers[0], Touch.activeFingers[1]);
            print(_currentZoom);
        }
        print("aaa");
        if(_currentZoom != null)
        {
            _currentZoom.Calculate();
            print("bbb");
            if(!_currentZoom.finger1.isActive || !_currentZoom.finger2.isActive)
            {
                _currentZoom = null;
            }
            else DoZoom();
        }
    }

    void DoZoom()
    {
        float delta = _currentZoom.ZoomDelta;
        if(Mathf.Abs(delta) < _swipeThreshold) return;

        Vector3 v = transform.position;
        v.y += delta*_zoomSensitivity;
        transform.position = v;
    }

    void OnFingerDown(Finger finger)
    {
        _cameraFinger = finger;
    }

    void OnFingerUp(Finger finger)
    {

    }
}
