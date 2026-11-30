using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
// Rigidbody of the player.
private Rigidbody rb; 

// Variable to keep track of collected "PickUp" objects.
private int count;

// Movement along X and Y axes.
private float movementX;
private float movementY;

// Speed at which the player moves.
public float speed = 0;

public GameObject restartButton;

// UI text component to display count of "PickUp" objects collected.
public TextMeshProUGUI countText;

// UI object to display winning text.
public GameObject winTextObject;

[Header("Magnet Power-Up")]
public float magnetRadius = 8f;       // Jarak jangkauan tarikan magnet
public float magnetPullSpeed = 12f;   // Kecepatan koin tertarik ke bola
public float magnetDuration = 5f;     // Durasi efek magnet (detik)
private bool isMagnetActive = false;

// Start is called before the first frame update.
void Start()
    {
       // Get and store the Rigidbody component attached to the player.
        rb = GetComponent<Rigidbody>();

 // Initialize count to zero.
        count = 0;

 // Update the count display.
        SetCountText();

 // Initially set the win text to be inactive.
        winTextObject.SetActive(false);

        if (restartButton != null)
        {
            restartButton.SetActive(false);
        }
    }

void Update()
    {
        // Jika magnet aktif, tarik semua PickUp di dalam radius
        if (isMagnetActive)
        {
            AttractPickUps();
        }
    }

void AttractPickUps()
    {
        // Cari semua collider di sekitar posisi player dalam jarak magnetRadius
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, magnetRadius);

        foreach (Collider col in hitColliders)
        {
            if (col.CompareTag("PickUp"))
            {
                // Gerakkan koin mendekati titik tengah bola
                col.transform.position = Vector3.MoveTowards(
                    col.transform.position,
                    transform.position,
                    magnetPullSpeed * Time.deltaTime
                );
            }
        }
    }
 
 // This function is called when a move input is detected.
void OnMove(InputValue movementValue)
    {
 // Convert the input value into a Vector2 for movement.
        Vector2 movementVector = movementValue.Get<Vector2>();

 // Store the X and Y components of the movement.
        movementX = movementVector.x; 
        movementY = movementVector.y; 
    }

 // FixedUpdate is called once per fixed frame-rate frame.
void FixedUpdate() 
    {
 // Create a 3D movement vector using the X and Y inputs.
        Vector3 movement = new Vector3 (movementX, 0.0f, movementY);

 // Apply force to the Rigidbody to move the player.
        rb.AddForce(movement * speed); 
    }

 
void OnTriggerEnter(Collider other) 
    {
 // Check if the object the player collided with has the "PickUp" tag.
 if (other.gameObject.CompareTag("PickUp")) 
        {
 // Deactivate the collided object (making it disappear).
            other.gameObject.SetActive(false);

 // Increment the count of "PickUp" objects collected.
            count = count + 1;

 // Update the count display.
            SetCountText();
        }

        else if (other.gameObject.CompareTag("Magnet"))
        {
            other.gameObject.SetActive(false);
            StartCoroutine(ActivateMagnetRoutine());
        }
    }

private IEnumerator ActivateMagnetRoutine()
    {
        isMagnetActive = true;
        yield return new WaitForSeconds(magnetDuration);
        isMagnetActive = false;
    }

private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, magnetRadius);
    }

 // Function to update the displayed count of "PickUp" objects collected.
void SetCountText() 
    {
 // Update the count text with the current count.
        countText.text = "Count: " + count.ToString();

 // Check if the count has reached or exceeded the win condition.
 if (count >= 10)
        {
 // Display the win text.
            winTextObject.SetActive(true);
            if (restartButton != null) restartButton.SetActive(true);

 // Destroy the enemy GameObject.
            Destroy(GameObject.FindGameObjectWithTag("Enemy"));
        }
    }

private void OnCollisionEnter(Collision collision)
{
 if (collision.gameObject.CompareTag("Enemy"))
    {
 // Destroy the current object
        Destroy(gameObject); 
 
 // Update the winText to display "You Lose!"
        winTextObject.gameObject.SetActive(true);
        winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
        if (restartButton != null) restartButton.SetActive(true);

            Destroy(gameObject);
 
    }

}


}