using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private PlayerMovement[] playerPrefab;
    [SerializeField] private PlayerHealth[] playerHealths;
    [SerializeField] private PlayerInteractions[] playerInteractions; 
    [SerializeField] private Transform[] playerFollowPoints;
    InputMap inputMap;

    int playerIndex = 0;
    int deadPlayers = 0;
    private bool isFollowing = false;
    [SerializeField] private bool inCombat = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputMap = InputMap.Instance;
        inputMap.NextPlayerEvent += NextPlayer;
        inputMap.FollowEvent += FollowPlayer;
        inputMap.MouseClickEvent += Clicked;
        playerPrefab[playerIndex].SetActive(true);
        playerInteractions[playerIndex].SetActive(true);
        playerHealths[playerIndex].OnDeath += AmountDead;
        // The rest should be false
        for (int i = 1; i < playerPrefab.Length; i++)
        {
            playerPrefab[i].SetActive(false);
            playerInteractions[i].SetActive(false);
        }
    }

    void NextPlayer()
    {
        if(isFollowing) return;

        playerPrefab[playerIndex].SetActive(false);
        playerInteractions[playerIndex].SetActive(false);
        playerIndex = (playerIndex + 1) % playerPrefab.Length;
        //
        int count = 0;
        while(playerHealths[playerIndex].IsPlayerDead() && count < 4)
        {
            count++;
            playerIndex = (playerIndex + 1) % playerPrefab.Length;         
        }
        if(playerHealths[playerIndex].IsPlayerDead()) Debug.Log("This playa dead "+count);
        playerPrefab[playerIndex].GrabCamera();
        playerPrefab[playerIndex].SetActive(true);
        playerInteractions[playerIndex].SetActive(true);
    }

    void FollowPlayer()
    {
        if(inCombat) return;
        isFollowing = !isFollowing;
        playerPrefab[0].SetActive(true);
        for (int i = 1; i < playerPrefab.Length; i++)
        {
            playerPrefab[i].SetActive(false);
        }
    }

    void Clicked()
    {
        //playerHealths[playerIndex].Hit(1);
    }

    void Update()
    {
        if (isFollowing)
        {
            for (int i = 1; i < playerPrefab.Length; i++)
            {
                Transform target = playerFollowPoints[i - 1];
                playerPrefab[i].Follow(target);
            }
        }
    }

    private void AmountDead(object sender, System.EventArgs e)
    {
        deadPlayers++;
    }


    
}
