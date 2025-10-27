using System.Runtime.CompilerServices;
using UnityEngine;

public class Character : MonoBehaviour {

    [SerializeField]
    private GameController _gameController;

    void OnCollisionEnter2D(Collision2D collision) {
        _gameController.onCharacterCollision(collision.collider.tag);
    }

}
