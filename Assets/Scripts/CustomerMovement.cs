
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class CustomerMovement : MonoBehaviour
{
    public Transform targetTable;
    public Transform exitPoint;
    public float waitAfterDelivery = 3f;

    private NavMeshAgent agent;
    private Animator animator;
    private bool isSeated = false;

    [Header("Sipariş İkonları")]
    public UnityEngine.UI.Image orderIcon;

    public Sprite cakeSprite;
    public Sprite coffeeSprite;
    public Sprite muffinSprite;
    private string[] orders =
    {
    "Cake",
    "Coffee",
    "Muffin"
    };
    private string currentOrder;
    private bool orderCompleted = false;

    [Header("Para Sistemi")]
    public MoneyManager moneyManager;

    private int earnedMoney = 0;
    private bool moneyPaid = false;

    [Header("Gün Sistemi")]
    public DayManager dayManager;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        if (orderIcon != null)
        {
            orderIcon.gameObject.SetActive(false);
        }

        Debug.Log("Atanan hedef nesne: " + targetTable.name);

        if (targetTable != null)
        {
            agent.SetDestination(targetTable.position);
        }
    }

    void Update()
    {
        if (!isSeated && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            isSeated = true;
            agent.isStopped = true;
            agent.ResetPath();
            agent.enabled = false;

            transform.position = new Vector3(8.74f, 0.43f, -1.628f);
            transform.rotation = Quaternion.Euler(0f, 96.1f, 0f);

            animator.SetBool("IsWalking", false);
            animator.CrossFade("Sitting Idle", 0.2f);

            currentOrder = orders[Random.Range(0, orders.Length)];

            if (orderIcon != null)
            {
                switch (currentOrder)
                {
                    case "Cake":
                        orderIcon.sprite = cakeSprite;
                        break;

                    case "Coffee":
                        orderIcon.sprite = coffeeSprite;
                        break;

                    case "Muffin":
                        orderIcon.sprite = muffinSprite;
                        break;
                }

                orderIcon.gameObject.SetActive(true);
            }
        }
        else if (!isSeated)
        {
            animator.SetBool("IsWalking", agent.velocity.sqrMagnitude > 0.1f);
        }

        if (orderCompleted && exitPoint != null && agent.enabled)
        {
            if (!agent.pathPending &&
                agent.remainingDistance <= agent.stoppingDistance + 0.1f)
            {
                if (!moneyPaid)
                {
                    moneyPaid = true;

                    if (moneyManager != null)
                    {
                        moneyManager.AddMoney(earnedMoney);
                    }

                    if (dayManager != null)
                    {
                        dayManager.CustomerFinished(earnedMoney);
                    }
                }

                Destroy(gameObject);
            }
        }
    }
    public void CheckDeliveredFood(string deliveredFoodName, GameObject deliveredFood, int deliveredPrice)
    {
        if (orderCompleted)
            return;

        string requested = currentOrder.Trim();
        string delivered = deliveredFoodName.Trim();

        if (string.Equals(
            requested,
            delivered,
            System.StringComparison.OrdinalIgnoreCase))
        {
            orderCompleted = true;
            earnedMoney = deliveredPrice;

            if (orderIcon != null)
                orderIcon.gameObject.SetActive(false);

            StartCoroutine(LeaveAfterDelivery(deliveredFood));
            Debug.Log("Doğru sipariş teslim edildi!");
        }
        else
        {
            Debug.Log("Yanlış yemek! İstenen: " + requested);
        }
    }

    private IEnumerator LeaveAfterDelivery(GameObject deliveredFood)
    {
        // Müşteri 3 saniye daha otursun.
        yield return new WaitForSeconds(waitAfterDelivery);

        // Masadaki yemek kaybolsun.
        if (deliveredFood != null)
            Destroy(deliveredFood);

        // Müşteri ayağa kalkıp çıkışa yürüsün.
        if (exitPoint != null)
        {
            // Önce yürüme animasyonuna geç.
            animator.SetBool("IsWalking", true);
            animator.CrossFade("HumanF@Walk01_Forward", 0.2f);

            // NavMeshAgent'i yeniden etkinleştir.
            agent.enabled = true;
            agent.Warp(transform.position);
            agent.isStopped = false;
            agent.SetDestination(exitPoint.position);
        }
        else
        {
            Debug.LogWarning("Exit Point atanmamış!");
        }
    }
}