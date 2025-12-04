using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using Unity.VisualScripting;

public class CustomerManager : MonoBehaviour
{   
    public static CustomerManager instance;

    [Header("Prefabs & Points")]
    [SerializeField] GameObject customerPrefab;
    [SerializeField] Transform[] spawnPoints;
    public Transform[] lineSlots;

    [Header("UI")]
    [SerializeField] TextMeshProUGUI dialogueText;
    [SerializeField] TextMeshProUGUI orderText;
    [SerializeField] Image orderImage;

    [SerializeField] Player player;
    [SerializeField] Transform customerHolder;

    public List<Customer> customerQueue = new List<Customer>();

    [SerializeField]Sprite defaultOrderImage;

    [System.Serializable]
    public class Item
    {
        public string itemName;
        public Sprite itemImage;
    }

    [SerializeField] Item[] item;

    int itemIndex;
    Coroutine typingCoroutine;
    bool isTyping = false;
    string fullText;
    bool dialogueRunning = false;

    float spawnInterval = 3f;
    float spawnTimer;
    [SerializeField] GameObject instructionPanel;
    

    void Awake()
    {
        instance = this;
    }

    public void StartDay()
    {   
        Time.timeScale = 1f;
        instructionPanel.SetActive(false);
        Invoke(nameof(SpawnCustomer), 10f);
    }

    void Update()
    {
        if ((Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)) && !dialogueRunning)
        {
            if (isTyping)
            {
                SkipTyping();
            }
            else
            {
                EndDialogue();
            }
        }

        //Customer Spawner
        spawnTimer += Time.deltaTime;

        if ((spawnTimer >= spawnInterval) && !GameTime.instance.dayEnded)
        {   
            SpawnCustomer();
            spawnTimer = 0;

            spawnInterval = Random.Range(5f, 10f);
        }

    }

    public void UpdateOrderUI(string _orderText, Sprite _orderImage)
    {
        orderText.text = _orderText;
        orderImage.sprite = _orderImage;
    }

    public void SpawnCustomer()
    {   
        itemIndex = Random.Range(0, item.Length);

        if (customerQueue.Count >= lineSlots.Length)
            return; // Queue full

        int spawnPoint = Random.Range(0, spawnPoints.Length);
        GameObject obj = Instantiate(customerPrefab, spawnPoints[spawnPoint].position, Quaternion.identity);
        obj.transform.SetParent(customerHolder);
        
        Customer newCustomer = obj.GetComponent<Customer>();
        customerQueue.Add(newCustomer);

        if(spawnPoint == 1)
        {
            obj.transform.localScale = new Vector3(-1, 1);
        }
        
        int index = customerQueue.Count - 1;
        newCustomer.MoveTo(lineSlots[index].position);

        newCustomer.exitPoint = spawnPoints[1 - spawnPoint];
        newCustomer.orderName = item[itemIndex].itemName;
        newCustomer.orderImage = item[itemIndex].itemImage;
        newCustomer.defaultOrderImage = defaultOrderImage;
    }

    public IEnumerator CustomerFinished(Customer customer)
    {
        // Remove from queue
        customerQueue.Remove(customer);

        yield return new WaitForSeconds(3f);

        // Move the customers forward
        MoveLineForward();
    }

    void MoveLineForward()
    {
        for (int i = 0; i < customerQueue.Count; i++)
        {
            customerQueue[i].MoveTo(lineSlots[i].position);
        }
    }

    public void AllCustomerLeaves()
    {
        foreach (Customer customer in customerQueue)
        {
            customer.leaving = true;
        }
        customerQueue.Clear();
    }

    public void StartDialogue(string text)
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        fullText = text;
        dialogueText.text = "";

        typingCoroutine = StartCoroutine(TypeAnimation(fullText));
    }

    IEnumerator TypeAnimation(string sentence, float typingSpeed = 0.05f)
    {
        isTyping = true;

        dialogueText.text = "";

        foreach (char letter in sentence)
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        typingCoroutine = null;
    }

    void SkipTyping()
    {
       
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        dialogueText.text = fullText;

        isTyping = false;
    }

    void EndDialogue()
    {
        if (isTyping)
        {
            SkipTyping();
            return;
        }

        dialogueText.text = "...";
    }

    

}
