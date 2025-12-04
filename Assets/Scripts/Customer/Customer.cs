using UnityEngine;

public class Customer : MonoBehaviour
{
    [SerializeField] float moveSpeed = 2f;

    Vector3 targetPosition;
    public Transform exitPoint;

    bool movingToLine = false;
    public bool leaving = false;
    bool reachedOrderPoint = false;

    [Header("Order Info")]
    public string orderName;
    public Sprite orderImage;
    public Sprite defaultOrderImage;

    [SerializeField] Animator animator;

    public Transform checkExit;
    
    void Update()
    {
        if (leaving)
        {   
            LeaveBakery();
            return; 
        }

        MoveTowardsLine();

        // Check if reached the order point
        if (!reachedOrderPoint && IsAtOrderPoint())
        {   
            animator.SetBool("isOrdering", true);
            reachedOrderPoint = true;
            StartOrderDialogue();
        }
    }

   
    // CUSTOMER MOVEMENT TO LINE SLOT
    void MoveTowardsLine()
    {
        if (!movingToLine) return;

        if (Vector3.Distance(transform.position, targetPosition) > 0.1f)
        {   
            animator.SetBool("isMoving", true);
            animator.SetBool("isOrdering", false);
            transform.position = Vector3.MoveTowards(
                transform.position, targetPosition,
                moveSpeed * Time.deltaTime);
        }
        else
        {   
            animator.SetBool("isMoving", false);
            transform.localScale = new Vector3(-1, 1);
            movingToLine = false; // Reached slot
        }
    }

    public void MoveTo(Vector3 pos)
    {
        targetPosition = pos;
        movingToLine = true;
        reachedOrderPoint = false;
    }

    
    // ORDER POINT CHECK
    bool IsAtOrderPoint()
    {
        // Must be first in queue to order
        if (CustomerManager.instance.customerQueue.Count == 0) return false;
        if (CustomerManager.instance.customerQueue[0] != this) return false;

        if (movingToLine) return false;

        // physically at the order point
        float dist = Vector3.Distance(transform.position,
            CustomerManager.instance.lineSlots[0].position);

        return dist < 0.1f; // Arrival threshold
    }

    void StartOrderDialogue()
    {   
        animator.SetBool("isOrdering", true);
        CustomerManager.instance.StartDialogue("Customer: Hello! I'd like a " + orderName + ", please.");
        CustomerManager.instance.UpdateOrderUI(orderName, orderImage);
    }

  
    // LEAVING THE BAKERY
    void LeaveBakery()
    {   
        animator.SetBool("isMoving", true);
        animator.SetBool("isOrdering", false);

        if(exitPoint.position.x > 0)
        {
            transform.localScale = new Vector3(1, 1);
        }
        
        transform.position = Vector3.MoveTowards(
            transform.position,
            exitPoint.position,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, exitPoint.position) < 0.1f)
        {
            Destroy(gameObject);
        }
    }

   
    // RECEIVING ORDER
    public void ReceiveOrder(GameObject item, int payment)
    {
        CustomerManager.instance.StartDialogue("Customer: Thanks! Here's " + payment + " pesos!");

        CurrencyManager.instance.AddCoins(payment);
        CustomerManager.instance.UpdateOrderUI("Order Done!", defaultOrderImage);

        StartCoroutine(

                // customer is done
                CustomerManager.instance.CustomerFinished(this));


        // Attach item to customer
        item.transform.SetParent(transform);
        item.transform.localPosition = new Vector3(0, -0.1f, 0);

        // Start leaving
        leaving = true;
        movingToLine = false; // Stop line movement
    }
}
