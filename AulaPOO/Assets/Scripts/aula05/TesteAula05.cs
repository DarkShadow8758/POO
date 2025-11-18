using Unity.VisualScripting;
using UnityEngine;

public class TesteAula05 : MonoBehaviour
{
    void Start()
    {
        Player player = new Player("Her�i", 100);
        Inimigo inimigo = new Inimigo("Monstro", 80, 15);

        player.gritar();
        inimigo.gritar();
        inimigo.reclamar();
        player.SetNome("Super Her�i");
        //Personagem p = new Personagem("Gen�rico", 50);
        //p.gritar();
       // p.SetVida(70);
    }

}
