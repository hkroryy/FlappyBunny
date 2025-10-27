using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameController : MonoBehaviour {

    #region VARIABLES

    [SerializeField]
    private Rigidbody2D _rigidbody2D;

    [SerializeField]
    private TextMeshPro _scoreText;

    [SerializeField]
    private GameObject _gameOverDisplay;

    [SerializeField]
    private Transform _floorTransform;
    [SerializeField]
    private Transform _floor2Transform;
    private Transform _currentFloorTransform = null;

    [SerializeField]
    private float _jumpForce;
    [SerializeField]
    private float _floorMoveSpeed;
    [SerializeField]
    private float _floorStartPositionX;
    [SerializeField]
    private float _floorEndPositionX;
    [SerializeField]
    private float _velocityLimitY = 15f;

    private int _score;

    private bool _gameOver;

    #endregion

    #region FUNCTIONS

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()  {
        _currentFloorTransform = _floorTransform;
        _score = 0;
        _gameOverDisplay.SetActive(false);
        _gameOver = false;
    }

    // Update is called once per frame
    void Update() {

        _rigidbody2D.linearVelocityY = Mathf.Clamp(_rigidbody2D.linearVelocityY, -999, _velocityLimitY);

        moveFloor();

        // Jump when the mouse is clicked or the screen is tapped using the new Input System

        if ((Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) || (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)) {
            jump();
        }
    }

    private void moveFloor() {

        if (_gameOver) {
            return;
        }

        _floorTransform.position += new Vector3(_floorMoveSpeed, 0, 0) * Time.deltaTime;

        _floor2Transform.position += new Vector3(_floorMoveSpeed, 0, 0) * Time.deltaTime;

        if (_currentFloorTransform.position.x <= _floorEndPositionX) {
            Transform otherFloor = getOtherFloor();

            _currentFloorTransform.position = new Vector3(otherFloor.position.x + 100, _currentFloorTransform.position.y, _currentFloorTransform.position.z);
            _currentFloorTransform = otherFloor;

        }
    }

    private Transform getOtherFloor() {
        
        if (_currentFloorTransform == _floorTransform) {
            return _floor2Transform;
        } else {
            return _floorTransform;
        }
    }

    private void jump() {

        if (_gameOver) {
            return;
        }
        
        _rigidbody2D.AddForceY(_jumpForce);
    }

    public void onCharacterCollision(string colliderTag) {

        if (colliderTag == "Pencil") {
            gameOver();
        }
        else if (colliderTag == "Point Wall") {
            addScore();
        }
    }
    
    private void gameOver() {
        _gameOverDisplay.SetActive(true);
        _gameOver = true;
    }

    private void addScore() {
        _score += 1;
        _scoreText.text = _score.ToString();
    }

    #endregion
}
