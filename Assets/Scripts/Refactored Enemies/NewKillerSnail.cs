using UnityEngine;
using UnityEngine.SceneManagement;

public class NewKillerSnail : NavMeshEnemy
{
    protected override void DamagePlayer()
    {
        SceneManager.LoadScene(0);
    }
}
