using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using PhysicsPlayground;

public class ProgressCheck : MonoBehaviour
{
    public PlaygroundGame playgroundGame;
    private bool victoryTriggered;

    public bool crystalCode;
    public bool dirtDug;
    public bool potionCrafted;
    public bool completedTome;
    public bool keySpawned;
    public bool eyeBlinded;
    public bool doorPrismOpen;
    public bool doorPrisonOpen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Update()
    {
        if (crystalCode && dirtDug && potionCrafted && completedTome && keySpawned && eyeBlinded && doorPrismOpen && doorPrisonOpen)
        {
            if (!victoryTriggered)
            {
                if (playgroundGame == null)
                    playgroundGame = FindObjectOfType<PlaygroundGame>();

                if (playgroundGame != null)
                {
                    victoryTriggered = true;
                    playgroundGame.YouEscaped();
                }
            }
        }
    }
}
