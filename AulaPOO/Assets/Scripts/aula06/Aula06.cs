using System.Collections.Generic;
using UnityEngine;

public class Aula06 : MonoBehaviour
{
    void Start()
    {
        List<Personagem> lista = new List<Personagem>();
        lista.Add(new Player("Heroi", 100));
        lista.Add(new Inimigo("Monstro", 100, 20));
        lista.Add(new Paladino("Cavaleiro", 100));
        foreach (IPersonagem p in lista)
        {
            p.ReceberDano(10);
        }
    }
}
