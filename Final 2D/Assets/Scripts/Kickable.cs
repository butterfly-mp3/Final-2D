using UnityEngine;

// Add an enum to represent an item's rarity.
public enum ItemRarity
{
    Common,
    Uncommon,
    Rare
};

public class Kickable : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidBody;
    [SerializeField] private GameObject _explosionVfxPrefab;
    [SerializeField] private ItemRarity _rarity;
    // Add a member variable to represent this item's rarity.

    private bool _wasKicked;
    private GameController _gameController;

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    private void Start ()
    {
        _gameController = GameObject.FindFirstObjectByType<GameController>();
    }

    // ------------------------------------------------------------------------
    public void Kick(Vector3 force)
    {
        if (!_wasKicked)
        {
            _wasKicked = true;
            _rigidBody.AddForce(force, ForceMode2D.Impulse);
            _gameController.Kicked(gameObject, _rarity);
        }
            
        
        // Set the 'was kicked' flag.

        // Add the input force to the rigidbody to make the item fly.

        // Let the GameController know this object was kicked.
    }
    // ------------------------------------------------------------------------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //  If this object was kicked, explode.
        if (_wasKicked && (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Wall")))
        {
            Debug.Log("exploded");
            Explode();
        }
    }

    // ------------------------------------------------------------------------
    private void Explode()
    {
        GameObject explosion = Instantiate(_explosionVfxPrefab);
        explosion.transform.position = transform.position;
        explosion.gameObject.SetActive(true);
        Destroy(gameObject);
    }
}
