using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public float speed = 10;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;

    private Rigidbody rb;
    private int count; // Bu satýrý ekledik, puaný sayacak
    private float movementX;
    private float movementY;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0; // Puaný sýfýrla
        SetCountText();
        winTextObject.SetActive(false); // Oyun baþýnda "Kazandýn" yazýsýný gizle
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 v = movementValue.Get<Vector2>();
        movementX = v.x;
        movementY = v.y;
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count = count + 1; // Puaný 1 artýr
            SetCountText();
        }
    }

    void SetCountText()
    {
        countText.text = "Puan: " + count.ToString();
        if (count >= 3) // Ekranda kaç küp varsa o sayýya ulaþýnca...
        {
            winTextObject.SetActive(true); // Kazandýn yazýsýný göster
        }
    }
}