using UnityEngine;

public class TesteAtvdd : MonoBehaviour
{
    void Start()
    {
        Player player = new Player("Soldadinho legal", 100);

        Espada espada = new Espada("Excalibur do tigrinho", 25);
        Revolver revolver = new Revolver("Colt .45 que usa munição de bazuca", 1);

        player.setArma(espada);
        player.setArma(revolver);

        Debug.Log("======= Armas =======");
        espada.Usar();
        revolver.Usar();

    }
}
