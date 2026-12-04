using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [System.Serializable]
    public class FoodPair
    {
        public GameObject counterFood;
        public GameObject handFood;
        public string foodName;
        public int price;
    }

    public FoodPair[] foods;

    public float interactionRange = 1.5f;

    private GameObject nearbyFood;
    private GameObject heldFood;
    public float trashRange = 1.5f;
    public Transform handPoint;
    public Transform[] trayFoodPoints;
    private GameObject[] trayFoods = new GameObject[2];
    public Transform[] tablePoints;
    public CustomerMovement customer;
    private Animator animator;
    private int trayLayerIndex;

    [Header("Tepsi Sistemi")]
    public GameObject trayCounter;
    public GameObject trayHand;
    private bool hasTray = false;
    void Start()
    {
        animator = GetComponent<Animator>();
        hasTray = false;

        trayLayerIndex = animator.GetLayerIndex("Tray Layer");

        if (trayLayerIndex != -1)
            animator.SetLayerWeight(trayLayerIndex, 0f);

        if (trayCounter != null)
            trayCounter.SetActive(true);

        if (trayHand != null)
            trayHand.SetActive(false);
    }
    void Update()
    {
        FindNearbyFood();

        if (Input.GetKeyDown(KeyCode.E))
        {
            // Henüz tepsiyi almadıysak önce tepsiyi kontrol et.
            if (!hasTray && IsNearTray())
            {
                PickUpTray();
            }
            // Tepsi elimizdeyse yiyecek alabiliriz.
            else if (hasTray && heldFood == null && nearbyFood != null)
            {
                PickUpFood();
            }
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (heldFood != null)
            {
                if (!TryThrowAway())
                {
                    TryPlaceOnTable();
                }
            }
            else if (hasTray)
            {
                DropTray();
            }
        }
    }
    bool IsNearTray()
    {
        if (trayCounter == null)
            return false;

        Collider[] colliders = Physics.OverlapSphere(
            transform.position,
            interactionRange
        );

        foreach (Collider col in colliders)
        {
            if (col.gameObject == trayCounter ||
                col.transform.IsChildOf(trayCounter.transform))
            {
                return true;
            }
        }

        return false;
    }
    void PickUpTray()
    {
        trayCounter.SetActive(false);
        trayHand.SetActive(true);

        hasTray = true;
        if (animator != null)
        {
            animator.SetBool("IsCarryingTray", true);

            if (trayLayerIndex != -1)
                animator.SetLayerWeight(trayLayerIndex, 1f);
        }

        Debug.Log("Tepsi alındı!");
    }
    void DropTray()
    {
        trayCounter.SetActive(true);
        trayHand.SetActive(false);

        hasTray = false;

        if (animator != null)
        {
            animator.SetBool("IsCarryingTray", false);

            if (trayLayerIndex != -1)
                animator.SetLayerWeight(trayLayerIndex, 0f);
        }

        Debug.Log("Tepsi tezgaha bırakıldı!");
    }
    void FindNearbyFood()
    {
       
        nearbyFood = null;

        Collider[] colliders = Physics.OverlapSphere(
            transform.position,
            interactionRange
        );

        float closestDistance = Mathf.Infinity;

        foreach (Collider col in colliders)
        {
            // TEZGAHTAKİ YEMEKLER
            foreach (FoodPair food in foods)
            {
                if (food.counterFood == col.gameObject)
                {
                    float distance = Vector3.Distance(
                        transform.position,
                        col.transform.position
                    );

                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        nearbyFood = food.counterFood;
                    }
                }
            }

            // MASADAKİ YEMEKLER
            foreach (Transform tablePoint in tablePoints)
            {
                if (col.transform.parent == tablePoint)
                {
                    float distance = Vector3.Distance(
                        transform.position,
                        col.transform.position
                    );

                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        nearbyFood = col.gameObject;
                    }
                }
            }
        }
    }

    void PickUpFood()
    {
        
        // MASADAKİ YEMEK
        if (nearbyFood != null && nearbyFood.transform.parent != null)
        {
            foreach (Transform tablePoint in tablePoints)
            {
                if (nearbyFood.transform.parent == tablePoint)
                {
                    heldFood = nearbyFood;

                    // Masadan alınca collider kapat
                    Collider foodCollider = heldFood.GetComponent<Collider>();

                    if (foodCollider != null)
                    {
                        foodCollider.enabled = false;
                    }

                    heldFood.transform.SetParent(trayFoodPoints[0], false);
                    heldFood.transform.localPosition = Vector3.zero;
                    heldFood.transform.localRotation = Quaternion.identity;

                    heldFood.SetActive(true);

                    Debug.Log("Masadaki yemek alındı!");

                    return;
                }
            }
        }

        // TEZGAHTAKİ YEMEK
        foreach (FoodPair food in foods)
        {
            if (food.counterFood == nearbyFood)
            {
                heldFood = food.handFood;

                food.counterFood.SetActive(false);

                // Elde collider kapalı
                Collider foodCollider = heldFood.GetComponent<Collider>();

                if (foodCollider != null)
                {
                    foodCollider.enabled = false;
                }

                heldFood.transform.SetParent(trayFoodPoints[0], false);
                heldFood.transform.localPosition = Vector3.zero;
                heldFood.transform.localRotation = Quaternion.identity;

                heldFood.SetActive(true);

                Debug.Log("Tezgahtaki yemek alındı!");

                break;
            }
        }
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position,
            interactionRange
        );
    }
    bool TryThrowAway()
    {
        Collider[] colliders = Physics.OverlapSphere(
            transform.position,
            trashRange
        );

        foreach (Collider col in colliders)
        {
            if (col.gameObject.layer == LayerMask.NameToLayer("Trash"))
            {
                heldFood.SetActive(false);
                heldFood = null;

                Debug.Log("Yemek çöpe atıldı!");

                return true;
            }
        }

        Debug.Log("Çöp kutusuna yeterince yakın değilsin.");
        return false;
    }
    void TryPlaceOnTable()
    {
        Transform closestTablePoint = null;
        float closestDistance = Mathf.Infinity;

        foreach (Transform tablePoint in tablePoints)
        {
            float distance = Vector3.Distance(
                transform.position,
                tablePoint.position
            );

            if (distance < closestDistance && distance <= interactionRange)
            {
                closestDistance = distance;
                closestTablePoint = tablePoint;
            }
        }
        
        if (closestTablePoint != null)
        {
            if (closestTablePoint.childCount > 0)
            {
                Debug.Log("Bu masada zaten yemek var!");
                return;
            }

            heldFood.transform.SetParent(closestTablePoint);
            heldFood.transform.localPosition = Vector3.zero;
            heldFood.transform.localRotation = Quaternion.identity;

            // Masaya koyunca collider aç
            Collider foodCollider = heldFood.GetComponent<Collider>();

            if (foodCollider != null)
            {
                foodCollider.enabled = true;
            }

            heldFood.SetActive(true);

            string deliveredFoodName = GetFoodName(heldFood);

            if (customer != null && !string.IsNullOrEmpty(deliveredFoodName))
            {
                int deliveredPrice = GetFoodPrice(heldFood);

                customer.CheckDeliveredFood(deliveredFoodName, heldFood, deliveredPrice);
            }

            heldFood = null;

            Debug.Log("Yemek masaya bırakıldı!");
        }
        else
        {
            Debug.Log("Yakında masa yok.");
        }
    }
    string GetFoodName(GameObject foodObject)
    {
        foreach (FoodPair food in foods)
        {
            if (food.handFood == foodObject ||
                food.counterFood == foodObject)
            {
                return food.foodName;
            }
        }

        return "";
    }
    int GetFoodPrice(GameObject foodObject)
    {
        foreach (FoodPair food in foods)
        {
            if (food.handFood == foodObject ||
                food.counterFood == foodObject)
            {
                return food.price;
            }
        }

        return 0;
    }
}