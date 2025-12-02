using UnityEngine;
using System;

public class roundManager : MonoBehaviour
{
    public static event Action NewRound;
    public static event Action EndGame;
    [SerializeField] private int roundNum;

    public void startNewRound() //just an event dispatcher
    {
        roundNum++;
        if (roundNum < 10)
        {
            NewRound?.Invoke();
        }
        else
        {
            EndGame?.Invoke();
        }
    }

    public void endRounds()
    {
        EndGame?.Invoke();
    }

    public int GetRound()
    {
        return roundNum;
    }
}
