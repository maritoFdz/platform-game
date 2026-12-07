using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class HeatZone : MonoBehaviour
{
    private HashSet<Player> playersInZone;
    [SerializeField] private int shrinksPerTime;
    [SerializeField] private float applyTime;

    private float applyCounter;
    private readonly List<Player> copy = new();
    private void Awake()
    {
        playersInZone = new HashSet<Player>();
    }

    private void Update()
    {
        if (applyTime <= applyCounter)
        {
            applyCounter = 0f;
            playersInZone.RemoveWhere(player => player == null);
            copy.Clear();
            copy.AddRange(playersInZone);

            foreach (Player player in copy)
            {
                if (player == null) continue;
                player.Shrink(true, shrinksPerTime);
            }
        }
        else
            applyCounter += Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Player>(out Player player) && !playersInZone.Contains(player))
        {
            if (playersInZone.Count == 0) applyCounter = 0f;
            if (player.IsFrozen) player.UnFreeze();
            playersInZone.Add(player);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Player>(out Player player))
            playersInZone.Remove(player);
    }
}
