using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using System.Threading;
using TMPro;
using Rewired;

public class NetPlayerManager : NetworkBehaviour
{
    [SerializeField] FirstPersonController myController;
    [SerializeField] Camera myCamera;
    [SerializeField] Transform plungerThrowTransform;
    [SerializeField] GameObject[] plungerObject;
    [SerializeField] NetworkManager networkManager;
    [SerializeField] GameObject meleeObject;
    [SerializeField] GameManager gameManager;
    [SerializeField] int meleeTimer;
    public float plungerTimer; //public for debuging
    [SerializeField] Animator animator;
    [SerializeField] PlayerSFXController sfxController;
    [SerializeField] TMP_Text damageText;
    [SerializeField] TMP_Text nameTag;
    [SerializeField] bool showDamage = true;
    [SerializeField] string currentGamemode;
    [SyncVar] bool meleeActive = false;
    [SyncVar] bool plungerActive = false;
    [SyncVar] public bool isPlayerWalking = false;
    [SyncVar] int currPlunger = 0;
    [SyncVar] public int score = 0;
    [SyncVar] public string playerName;
    [SyncVar] public int myPlayerNumber;

    Player player;

    void Start()
    {
        //Check weather the player object belongs to the client or not and turn on the script and camera if so
        if (isLocalPlayer)// isLocalPlayer returns weather the current playerobject belonges to the client or not
        {
            myController.enabled = true;
            myCamera.enabled = true;

        }

        player = ReInput.players.GetPlayer(0);

        networkManager = FindObjectOfType<NetworkManager>();
        sfxController = GetComponent<PlayerSFXController>();
        currentGamemode = FindObjectOfType<ServerSettings>().gamemode;
        gameManager = FindObjectOfType<GameManager>();
        if (currentGamemode == "classic" & isLocalPlayer)
        {
            score = 1;
        }
        if (isLocalPlayer)
        {
            playerName = HeathenEngineering.SteamworksIntegration.UserData.Get().Name.ToString();

            nameTag.enabled = false;
            //Debug.LogError("");
            nameTag.text = playerName;
        }
        


            Respawn();

        
    }

    private void Update()
    {
        nameTag.text = playerName;
        if (meleeTimer > 0 &isLocalPlayer)
        {
            meleeActive = true;
        }
        else if (isLocalPlayer)
        {
            meleeActive = false;
        }
        if (plungerTimer > 0 & isLocalPlayer)
        {
            plungerActive = false;
        }
        else if (isLocalPlayer)
        {
            plungerActive = true;
        }
        if (meleeActive == true)
        {
            meleeObject.SetActive(true);

        }
        else
        {
            meleeObject.SetActive(false);
        }
        if (player.GetButtonDown("Throw") & isLocalPlayer)
        {
            if (plungerActive)
            {
                currPlunger = PlayerPrefs.GetInt("currPlunger", 0);

                //Sets Cooldown
                PlungerProgectile proj = plungerObject[currPlunger].GetComponent<PlungerProgectile>();
                if (proj == null)
                {
                    proj = new PlungerProgectile();
                    proj.projPowerMult = 1;
                }
                plungerTimer = proj.projCooldown;
                sfxController.PlayThrowSFX();
                cmdItemThrowSpawn(gameObject, currPlunger);
                animator.SetTrigger("Throw");
            }
            
            
        }
        else if (player.GetButtonDown("Slap") & isLocalPlayer)
        {
            meleeTimer = 10;
            animator.SetTrigger("Slap");
        }
        if (myController.isWalking & isLocalPlayer)
        {
            animator.SetBool("IsWalking", true);

        }
        else if (isLocalPlayer)
        {
            animator.SetBool("IsWalking", false);

        }
        
        if (damageText != null)
        {
            damageText.enabled = showDamage;
            if (isLocalPlayer)
            {
                damageText.text = myController.playerDamage.ToString() + "x";
                damageText.color = new Color(1, 1 / myController.playerDamage, 1/ myController.playerDamage);

            }
            else
            {
                Destroy(damageText.gameObject);
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (showDamage == true)
            {
                showDamage = false;
            }
            else
            {
                showDamage = true;
            }
        }

        

    }

    private void FixedUpdate()
    {
        if (isLocalPlayer )
        {
            meleeTimer--;
            plungerTimer--;
        }
    }

    [Command]
    void cmdItemThrowSpawn(GameObject player, int plunger)
    {

        GameObject obj = plungerObject[plunger];
        Transform pos = plungerThrowTransform;
        obj.transform.position = pos.position;
        obj.transform.rotation = pos.rotation;
        obj = Instantiate(obj);
        
        NetworkServer.Spawn(obj, player);
        

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Respawn" & isLocalPlayer)
        {
            Respawn();
        }
    }

    public void Respawn()
    {
        if (isLocalPlayer)
        {
            if (currentGamemode == "classic")
            {
                score--;
                //gameManager.CheckPlayerScore(score, playerName);

                //Debug.LogError("HI :), Score is " + score);
            }
        }
        transform.position = networkManager.GetStartPosition().position;
        myController.playerDamage = 0f;
        sfxController.PlayRespawnSFX();
        
    }


}
