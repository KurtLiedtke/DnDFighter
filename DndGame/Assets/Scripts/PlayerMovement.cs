using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private bool isActive = false;
    private Transform camera;
    private Coroutine moveCam;
    InputMap inputMap;
    
    
    void Start()
    {
        inputMap = InputMap.Instance;
        
    }


    void Update()
    {
        HandleMovement();    
    }

    void HandleMovement()
    {
        if (!isActive) return;

        Vector2 movementInput = InputMap.Instance.GetMovementInput();
        Vector3 movement = new Vector3(movementInput.x, movementInput.y, 0f);
        transform.Translate(movement * Time.deltaTime * 5f);
    }

    

    public void SetActive(bool active)
    {
        isActive = active;
    }

    public void Follow(Transform target)
    {
        if (target != null)
        {
            transform.position = Vector3.Lerp(transform.position, target.position, Time.deltaTime * 5f);
        }
    }

    public void GrabCamera()
    {
        camera = Camera.main.transform;
        camera.parent = transform;
        moveCam = StartCoroutine(MoveCam());
    }

    private IEnumerator MoveCam()
    {
        while (true)
        {
            Vector2 move = Vector2.Lerp(camera.localPosition, Vector2.zero, .3f); 
            yield return new WaitForSeconds(.0001f);
            Debug.Log(move);
            camera.localPosition = new Vector3(move.x,move.y,-10);
            if(camera.localPosition == new Vector3(0, 0, -10))
            {
                Debug.Log("Here");
                yield break;
                
            }
        }
        
    }
    
}
